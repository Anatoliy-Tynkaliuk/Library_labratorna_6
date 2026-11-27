using LibraryGrpcServer.Models;
using LibraryGrpcServer.Services;
using Microsoft.EntityFrameworkCore;

var builder =
    WebApplication.CreateBuilder(args);


builder.Services.AddGrpc();


builder.Services.AddDbContext<LibraryDbContext>(
    options =>
        options.UseSqlServer(
            builder.Configuration
                .GetConnectionString(
                    "LibraryConnection"
                )
        )
);


var app = builder.Build();


app.MapGrpcService<ReadersGrpcService>();

app.MapGrpcService<AuthorsGrpcService>();

app.MapGrpcService<BooksGrpcService>();

app.MapGrpcService<LoansGrpcService>();


app.MapGet(
    "/",
    () =>
        "Library gRPC Server is running."
);


app.Run();