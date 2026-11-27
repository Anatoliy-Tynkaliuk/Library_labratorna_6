using LibraryGrpc;
using LibraryGrpcWebClient.Components;

var builder =
    WebApplication.CreateBuilder(args);


builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();


string grpcUrl =
    builder.Configuration["GrpcServerUrl"]
    ?? throw new InvalidOperationException(
        "GrpcServerUrl is not configured."
    );


builder.Services.AddGrpcClient<
    ReadersGrpc.ReadersGrpcClient>(
    options =>
    {
        options.Address =
            new Uri(grpcUrl);
    });


builder.Services.AddGrpcClient<
    AuthorsGrpc.AuthorsGrpcClient>(
    options =>
    {
        options.Address =
            new Uri(grpcUrl);
    });


builder.Services.AddGrpcClient<
    BooksGrpc.BooksGrpcClient>(
    options =>
    {
        options.Address =
            new Uri(grpcUrl);
    });


builder.Services.AddGrpcClient<
    LoansGrpc.LoansGrpcClient>(
    options =>
    {
        options.Address =
            new Uri(grpcUrl);
    });


var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(
        "/Error",
        createScopeForErrors: true
    );

    app.UseHsts();
}


app.UseHttpsRedirection();

app.UseAntiforgery();


app.MapStaticAssets();


app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();


app.Run();