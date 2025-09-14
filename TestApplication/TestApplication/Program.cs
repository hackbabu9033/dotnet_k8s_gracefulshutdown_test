var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/health", () => Results.Ok("Healthy"));

app.MapGet("/", async (HttpContext context, CancellationToken ct) =>
{
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Received request...");

    try
    {
        // 模擬長時間處理的工作 (20 秒)
        await Task.Delay(TimeSpan.FromSeconds(20), ct);

        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Finished request.");
        return Results.Ok("Done");
    }
    catch (TaskCanceledException)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Request cancelled due to shutdown.");
        return Results.StatusCode(499); // 表示被中斷
    }
});

// 記錄關閉流程
var lifetime = app.Lifetime;
lifetime.ApplicationStopping.Register(() =>
{
    Console.WriteLine(">>> ApplicationStopping triggered...");
});
lifetime.ApplicationStopped.Register(() =>
{
    Console.WriteLine(">>> ApplicationStopped triggered...");
});

app.Run();