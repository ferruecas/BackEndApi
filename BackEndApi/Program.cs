using BackEndApi.Models;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.EntityFrameworkCore;
using BackEndApi.Services.Contrato;
using BackEndApi.Services.Implementacion;
using AutoMapper;
using BackEndApi.DTO;
using BackEndApi.Utilidades;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<DbempleadoContext>(
    options =>
    {
        options.UseSqlServer(builder.Configuration.GetConnectionString("MyDatabaseConnection"));
    });

builder.Services.AddScoped<IDepartamentoService, DepartamentoService>();
builder.Services.AddScoped<IEmpleadoService, EmpleadoService>();
//configuracion automaper
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));
//configuracion cords
builder.Services.AddCors(options =>
{
    options.AddPolicy("NuevaPolitica", app =>
    {
        app.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();

    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

#region API REST
app.MapGet("/Departamento/lista", async (
    IDepartamentoService _departametoServicio,
    IMapper _mapper
    ) =>
{
    var listaDepartamento = await _departametoServicio.GetList();
    var listaDepartamentoDTO =_mapper.Map<List<DepartamentoDTO>>(listaDepartamento);

    if (listaDepartamentoDTO.Count>0)
    {
        return Results.Ok(listaDepartamentoDTO);

    }
    else
    {
        return Results.NotFound();
    }
});

app.MapGet("/Departamento/empleado", async (
    IEmpleadoService _empleadoServicio,
    IMapper _mapper
    ) =>
{
    var listaEmpleado = await _empleadoServicio.GetList();
    var listaEmpleadoDTO = _mapper.Map<List<EmpleadoDTO>>(listaEmpleado);

    if (listaEmpleadoDTO.Count > 0)
    {
        return Results.Ok(listaEmpleadoDTO);

    }
    else
    {
        return Results.NotFound();
    }

});
//crear empleado
app.MapPost("/empleado/guardar", async (
    EmpleadoDTO modelo,
    IEmpleadoService _empleadoServicio,
    IMapper _mapper
    ) =>
{
    var _empleado = _mapper.Map<Empleado>(modelo);
    var _empleadoCreado = await _empleadoServicio.Add(_empleado);

    if (_empleadoCreado.IdEmpleado != 0)
    {
        return Results.Ok(_mapper.Map<EmpleadoDTO>(_empleadoCreado));

    }
    else
    {
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }

});

app.MapPut("/empleado/eliminar/{idEmpleado}", async (
    int idEmpleado,
    EmpleadoDTO modelo,
    IEmpleadoService _empleadoServicio,
    IMapper _mapper
    ) =>
{

    var _encontrado = await _empleadoServicio.Get(idEmpleado);
    if (_encontrado is null)
    {
        return Results.NotFound();
    }

    var respuesta = await _empleadoServicio.Delete(_encontrado);

    if (respuesta)
    {
        return Results.Ok(_mapper.Map<EmpleadoDTO>(_encontrado));
    }
    else
    {
        return Results.NotFound();
    }

});


#endregion

app.UseCors("NuevaPolitica");
app.Run();

