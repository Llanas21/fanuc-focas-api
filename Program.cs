using FanucFocas18iAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<ConnectionService>();
builder.Services.AddSingleton<ControlService>();
builder.Host.UseWindowsService(); 
builder.WebHost.UseUrls("http://*:5000");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

app.MapPost("/connections", (ConnectRequest request, ConnectionService connection) =>
{
    try
    {
        connection.Connect(request.Ip, request.Port, request.Timeout);
        return Results.Ok("Connected.");
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

app.MapGet("/connections/handle", (ConnectionService connection) =>
{
    try
    {
        ushort handle = connection.Handle;
        return Results.Ok(handle);
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

app.MapDelete("/connections", (ConnectionService connection) =>
{
    connection.Disconnect();
    return Results.Ok("Disconnected.");
});

// Endpoint para leer las posiciones absolutas de todos los ejes
app.MapGet("/positions/absolute", (ControlService control) =>
{
    try
    {
        int[] positions = control.GetAbsPositions();
        return Results.Ok(positions);
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// Endpoint para leer la posicion absoluta de un eje
app.MapGet("/positions/absolute/{axis}", (int axis, ControlService control) =>
{
    try
    {
        int position = control.GetAbsPosition(axis);
        return Results.Ok(position);
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// Endpoint para leer las posiciones de m�quina de todos los ejes
app.MapGet("/positions/machine", (ControlService control) =>
{
    try
    {
        int[] positions = control.GetMachPositions();
        return Results.Ok(positions);
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// Endpoint para leer la posicion de m�quina de un eje
app.MapGet("/positions/machine/{axis}", (int axis, ControlService control) =>
{
    try
    {
        int position = control.GetMachPosition(axis);
        return Results.Ok(position);
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// Endpoint para mover un eje en modo jog
app.MapPost("/control/jog/start", (JogRequest request, ControlService control) =>
{
    try
    {
        control.StartJog(request.Axis, (sbyte)request.Direction);
        return Results.Ok($"Jog in axis {request.Axis} with direction {request.Direction} started.");
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// Endpoint para mover un eje con feedrate en modo jog
app.MapPost("/control/jog/feedrate/start", (JogFeedrateRequest request, ControlService control) =>
{
    try
    {
        control.StartJogFeedrate(request.Axis, (sbyte)request.Direction, request.Feedrate);
        return Results.Ok($"Jog in axis {request.Axis} with direction {request.Direction} and feedrate {request.Feedrate} started.");
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// Endpoint para detener un eje en modo jog
app.MapPost("/control/jog/stop", (JogStopRequest request, ControlService control) =>
{
    try
    {
        control.StopJog([request.axis1, request.axis2]);
        return Results.Ok($"Axis stopped in jog mode.");
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// Endpoint para obtener el modo
app.MapGet("/status/info", (ControlService control) =>
{
    try
    {
        short[] info = control.GetInfoStatus();
        return Results.Ok(info);
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// Endpoint para obtener el modo
//app.MapGet("/mode", (ControlService control) =>
//{
//    try
//    {
//        int mode = control.GetMode();
//        return Results.Ok(mode);
//    }
//    catch (Exception e)
//    {
//        return Results.Problem(e.Message);
//    }
//});

// Endpoint para obtener el modo
//app.MapGet("/alarm", (ControlService control) =>
//{
//    try
//    {
//        List<string> alarm = control.GetAlarm();
//        return Results.Ok(alarm);
//    }
//    catch (Exception e)
//    {
//        return Results.Problem(e.Message);
//    }
//});



// Endpoint para obtener el feedrate
app.MapGet("/feedrate", (ControlService control) =>
{
    try
    {
        int feedrate = control.GetFeedrate();
        return Results.Ok(feedrate);
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// // Endpoint para mover un eje con feedrate en modo jog
// app.MapPost("/control/jog/feedrate/start", (JogFeedrateRequest request, ControlService control) =>
// {
//     try
//     {
//         control.StartJogFeedrate(request.Axis, (sbyte)request.Direction, request.Feedrate);
//         return Results.Ok($"Jog in axis {request.Axis} with direction {request.Direction} and feedrate {request.Feedrate} started.");
//     }
//     catch (Exception e)
//     {
//         return Results.Problem(e.Message);
//     }
// });

// Endpoint para obtener el modo



// Endpoint para set del modo
app.MapPost("/mode", (ControlService control, short mode) =>
{
    try
    {
        control.SetMode(mode);
        return Results.Ok($"Mode {mode} setted.");
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// Endpoint para set del modo
app.MapPost("/feedrate", (ControlService control, short feedrate) =>
{
    try
    {
        control.SetFeedrate(feedrate);
        return Results.Ok($"Feedrate {feedrate} setted.");
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// Endpoint para set del modo
app.MapPost("/rapid-traverse", (ControlService control, short rapidTraverse) =>
{
    try
    {
        control.SetRapidTraverse(rapidTraverse);
        return Results.Ok($"Rapid traverse {rapidTraverse} setted.");
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// Endpoint para set del modo
app.MapPost("/control/cycle/start", (ControlService control, bool value) =>
{
    try
    {
        control.StartCycle(value);
        return Results.Ok($"Cycle started.");
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// Endpoint para set del modo
app.MapPost("/control/cycle/stop", (ControlService control, bool value) =>
{
    try
    {
        control.StopCycle(value);
        return Results.Ok($"Cycle started.");
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// Endpoint para set del modo
app.MapPost("/control/reset", (ControlService control, bool value) =>
{
    try
    {
        control.Reset(value);
        return Results.Ok($"Reset.");
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// Endpoint para set del modo
app.MapPost("/control/home", (ControlService control, bool value) =>
{
    try
    {
        control.Home(value);
        return Results.Ok($"Home.");
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// Endpoint para leer la posicion de m�quina de un eje
app.MapGet("/program/main", (ControlService control) =>
{
    try
    {
        string program = control.GetMainProgram();
        return Results.Ok(program);
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// Endpoint para leer la posicion de m�quina de un eje
app.MapGet("/program", (ControlService control, int programNum) =>
{
    try
    {
        string program = control.GetProgram((short)programNum);
        return Results.Ok(program);
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

// Endpoint para leer la posicion de m�quina de un eje
app.MapGet("/programs/all", (ControlService control) =>
{
    try
    {
        string[] programs = control.GetPrograms();
        return Results.Ok(programs);
    }
    catch (Exception e)
    {
        return Results.Problem(e.Message);
    }
});

app.Run();

public record ConnectRequest(string Ip, ushort Port, int Timeout);

public record JogRequest(short Axis, int Direction);
public record JogStopRequest(short axis1, short axis2);
public record JogFeedrateRequest(short Axis, int Direction, int Feedrate);