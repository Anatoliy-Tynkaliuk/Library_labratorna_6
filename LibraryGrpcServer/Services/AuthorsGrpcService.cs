using Grpc.Core;
using LibraryGrpc;
using LibraryGrpcServer.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryGrpcServer.Services;

public class AuthorsGrpcService
    : AuthorsGrpc.AuthorsGrpcBase
{
    private readonly LibraryDbContext _context;


    public AuthorsGrpcService(
        LibraryDbContext context)
    {
        _context = context;
    }


    public override async Task<AuthorListReply> GetAll(
        EmptyRequest request,
        ServerCallContext context)
    {
        var authors = await _context.Authors

            .AsNoTracking()

            .OrderBy(a => a.LastName)
            .ThenBy(a => a.FirstName)

            .Select(a => new AuthorMessage
            {
                Id = a.Id,

                LastName = a.LastName,

                FirstName = a.FirstName,

                MiddleName =
                    a.MiddleName ?? ""
            })

            .ToListAsync();


        var reply =
            new AuthorListReply();


        reply.Authors.AddRange(authors);

        return reply;
    }


    public override async Task<AuthorMessage> GetById(
        IdRequest request,
        ServerCallContext context)
    {
        var author = await _context.Authors

            .AsNoTracking()

            .Where(a =>
                a.Id == request.Id)

            .Select(a => new AuthorMessage
            {
                Id = a.Id,

                LastName = a.LastName,

                FirstName = a.FirstName,

                MiddleName =
                    a.MiddleName ?? ""
            })

            .FirstOrDefaultAsync();


        if (author == null)
        {
            throw new RpcException(
                new Status(
                    StatusCode.NotFound,
                    "Author not found."
                )
            );
        }


        return author;
    }


    public override async Task<AuthorMessage> Create(
        AuthorMessage request,
        ServerCallContext context)
    {
        var author = new Author
        {
            LastName =
                request.LastName,

            FirstName =
                request.FirstName,

            MiddleName =
                string.IsNullOrWhiteSpace(
                    request.MiddleName)
                    ? null
                    : request.MiddleName
        };


        _context.Authors.Add(author);

        await _context.SaveChangesAsync();


        request.Id = author.Id;

        return request;
    }


    public override async Task<OperationReply> Update(
        AuthorMessage request,
        ServerCallContext context)
    {
        var author =
            await _context.Authors
                .FindAsync(request.Id);


        if (author == null)
        {
            throw new RpcException(
                new Status(
                    StatusCode.NotFound,
                    "Author not found."
                )
            );
        }


        author.LastName =
            request.LastName;

        author.FirstName =
            request.FirstName;

        author.MiddleName =
            string.IsNullOrWhiteSpace(
                request.MiddleName)
                ? null
                : request.MiddleName;


        await _context.SaveChangesAsync();


        return new OperationReply
        {
            Success = true,

            Message =
                "Author updated successfully."
        };
    }


    public override async Task<OperationReply> Delete(
        IdRequest request,
        ServerCallContext context)
    {
        var author =
            await _context.Authors

                .Include(a => a.Books)

                .FirstOrDefaultAsync(
                    a => a.Id == request.Id
                );


        if (author == null)
        {
            throw new RpcException(
                new Status(
                    StatusCode.NotFound,
                    "Author not found."
                )
            );
        }


        author.Books.Clear();

        _context.Authors.Remove(author);


        await _context.SaveChangesAsync();


        return new OperationReply
        {
            Success = true,

            Message =
                "Author deleted successfully."
        };
    }
}