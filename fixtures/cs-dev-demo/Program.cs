// cs-dev-demo — lane machinery fixture. Minimal web surface:
//   /health  — fabric reachability probe (positive evidence for the lane spec)
//   /version — hot-reload marker: the spec edits the literal below, watches the
//              answer change through the virtiofs mount, then restores it.
// BCL-only — no package restores, no admissions.

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://0.0.0.0:3022");

var app = builder.Build();

app.MapGet("/health", () => Results.Json(new { status = "ok", service = "cs-dev-demo" }));
app.MapGet("/version", () => Results.Text("CS-DEV-DEMO-V1"));

app.Run();
