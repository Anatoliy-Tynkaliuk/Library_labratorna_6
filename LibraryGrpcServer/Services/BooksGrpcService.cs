using Grpc.Core;
using LibraryGrpc;
using LibraryGrpcServer.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryGrpcServer.Services;

public class BooksGrpcService
    : BooksGrpc.BooksGrpcBase
{
    private readonly LibraryDbContext _context;


    public BooksGrpcService(
        LibraryDbContext context)
    {
        _context = context;
    }


    public override async Task<BookListReply> GetAll(
        EmptyRequest request,
        ServerCallContext context)
    {
        var books = await _context.Books

            .AsNoTracking()

            .OrderBy(b => b.Title)

            .Select(b => new
            {
                b.Id,

                b.Title,

                b.Price,

                Authors = b.Authors

                    .Select(a =>
                        a.LastName + " " +
                        a.FirstName + " " +
                        (a.MiddleName ?? ""))

                    .ToList()
            })

            .ToListAsync();


        var reply =
            new BookListReply();


        foreach (var book in books)
        {
            var message =
                new BookMessage
                {
                    Id = book.Id,

                    Title = book.Title,

                    Price =
                        (double)book.Price
                };


            message.Authors.AddRange(
                book.Authors);


            reply.Books.Add(message);
        }


        return reply;
    }


    public override async Task<BookMessage> GetById(
        IdRequest request,
        ServerCallContext context)
    {
        var book = await _context.Books

            .AsNoTracking()

            .Where(b =>
                b.Id == request.Id)

            .Select(b => new
            {
                b.Id,

                b.Title,

                b.Price,

                AuthorIds =
                    b.Authors
                        .Select(a => a.Id)
                        .ToList(),

                Authors =
                    b.Authors

                        .Select(a =>
                            a.LastName + " " +
                            a.FirstName + " " +
                            (a.MiddleName ?? ""))

                        .ToList()
            })

            .FirstOrDefaultAsync();


        if (book == null)
        {
            throw new RpcException(
                new Status(
                    StatusCode.NotFound,
                    "Book not found."
                )
            );
        }


        var result = new BookMessage
        {
            Id = book.Id,

            Title = book.Title,

            Price =
                (double)book.Price
        };


        result.AuthorIds.AddRange(
            book.AuthorIds);

        result.Authors.AddRange(
            book.Authors);


        return result;
    }


    public override async Task<BookMessage> Create(
        BookMessage request,
        ServerCallContext context)
    {
        var book = new Book
        {
            Title =
                request.Title,

            Price =
                (decimal)request.Price
        };


        var ids =
            request.AuthorIds.ToList();


        var authors =
            await _context.Authors

                .Where(a =>
                    ids.Contains(a.Id))

                .ToListAsync();


        foreach (var author in authors)
        {
            book.Authors.Add(author);
        }


        _context.Books.Add(book);

        await _context.SaveChangesAsync();


        request.Id = book.Id;

        return request;
    }


    public override async Task<OperationReply> Update(
        BookMessage request,
        ServerCallContext context)
    {
        var book =
            await _context.Books

                .Include(b => b.Authors)

                .FirstOrDefaultAsync(
                    b => b.Id == request.Id
                );


        if (book == null)
        {
            throw new RpcException(
                new Status(
                    StatusCode.NotFound,
                    "Book not found."
                )
            );
        }


        book.Title =
            request.Title;

        book.Price =
            (decimal)request.Price;


        book.Authors.Clear();


        var ids =
            request.AuthorIds.ToList();


        var authors =
            await _context.Authors

                .Where(a =>
                    ids.Contains(a.Id))

                .ToListAsync();


        foreach (var author in authors)
        {
            book.Authors.Add(author);
        }


        await _context.SaveChangesAsync();


        return new OperationReply
        {
            Success = true,

            Message =
                "Book updated successfully."
        };
    }


    public override async Task<OperationReply> Delete(
        IdRequest request,
        ServerCallContext context)
    {
        bool hasLoans =
            await _context.Loans

                .AnyAsync(l =>
                    l.BookId == request.Id);


        if (hasLoans)
        {
            throw new RpcException(
                new Status(
                    StatusCode.FailedPrecondition,

                    "Book cannot be deleted because loan records exist."
                )
            );
        }


        var book =
            await _context.Books

                .Include(b => b.Authors)

                .FirstOrDefaultAsync(
                    b => b.Id == request.Id
                );


        if (book == null)
        {
            throw new RpcException(
                new Status(
                    StatusCode.NotFound,
                    "Book not found."
                )
            );
        }


        book.Authors.Clear();

        _context.Books.Remove(book);


        await _context.SaveChangesAsync();


        return new OperationReply
        {
            Success = true,

            Message =
                "Book deleted successfully."
        };
    }
}