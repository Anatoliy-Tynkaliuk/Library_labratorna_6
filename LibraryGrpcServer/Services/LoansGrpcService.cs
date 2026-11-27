using System.Globalization;
using Grpc.Core;
using LibraryGrpc;
using LibraryGrpcServer.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryGrpcServer.Services;

public class LoansGrpcService
    : LoansGrpc.LoansGrpcBase
{
    private readonly LibraryDbContext _context;


    public LoansGrpcService(
        LibraryDbContext context)
    {
        _context = context;
    }


    public override async Task<LoanListReply> GetAll(
        EmptyRequest request,
        ServerCallContext context)
    {
        var loans = await _context.Loans

            .AsNoTracking()

            .OrderByDescending(l =>
                l.IssueDate)

            .Select(l => new
            {
                l.Id,

                l.ReaderId,

                l.BookId,

                Reader =
                    l.Reader.LastName + " " +
                    l.Reader.FirstName,

                Book =
                    l.Book.Title,

                Authors =
                    l.Book.Authors

                        .Select(a =>
                            a.LastName + " " +
                            a.FirstName + " " +
                            (a.MiddleName ?? ""))

                        .ToList(),

                l.IssueDate,

                l.ReturnDate
            })

            .ToListAsync();


        var reply =
            new LoanListReply();


        foreach (var loan in loans)
        {
            var message =
                new LoanMessage
                {
                    Id =
                        loan.Id,

                    ReaderId =
                        loan.ReaderId,

                    BookId =
                        loan.BookId,

                    Reader =
                        loan.Reader,

                    Book =
                        loan.Book,

                    IssueDate =
                        loan.IssueDate
                            .ToString("yyyy-MM-dd"),

                    ReturnDate =
                        loan.ReturnDate
                            .ToString("yyyy-MM-dd")
                };


            message.Authors.AddRange(
                loan.Authors);


            reply.Loans.Add(message);
        }


        return reply;
    }


    public override async Task<LoanMessage> GetById(
        IdRequest request,
        ServerCallContext context)
    {
        var loan = await _context.Loans

            .AsNoTracking()

            .Where(l =>
                l.Id == request.Id)

            .Select(l => new
            {
                l.Id,

                l.ReaderId,

                l.BookId,

                Reader =
                    l.Reader.LastName + " " +
                    l.Reader.FirstName,

                Book =
                    l.Book.Title,

                Authors =
                    l.Book.Authors

                        .Select(a =>
                            a.LastName + " " +
                            a.FirstName + " " +
                            (a.MiddleName ?? ""))

                        .ToList(),

                l.IssueDate,

                l.ReturnDate
            })

            .FirstOrDefaultAsync();


        if (loan == null)
        {
            throw new RpcException(
                new Status(
                    StatusCode.NotFound,
                    "Loan not found."
                )
            );
        }


        var result =
            new LoanMessage
            {
                Id =
                    loan.Id,

                ReaderId =
                    loan.ReaderId,

                BookId =
                    loan.BookId,

                Reader =
                    loan.Reader,

                Book =
                    loan.Book,

                IssueDate =
                    loan.IssueDate
                        .ToString("yyyy-MM-dd"),

                ReturnDate =
                    loan.ReturnDate
                        .ToString("yyyy-MM-dd")
            };


        result.Authors.AddRange(
            loan.Authors);


        return result;
    }


    public override async Task<LoanMessage> Create(
        LoanMessage request,
        ServerCallContext context)
    {
        await ValidateReferences(
            request.ReaderId,
            request.BookId);


        DateTime issueDate =
            ParseDate(
                request.IssueDate);


        DateTime returnDate =
            ParseDate(
                request.ReturnDate);


        if (returnDate < issueDate)
        {
            throw new RpcException(
                new Status(
                    StatusCode.InvalidArgument,

                    "Return date cannot be earlier than issue date."
                )
            );
        }


        var loan = new Loan
        {
            ReaderId =
                request.ReaderId,

            BookId =
                request.BookId,

            IssueDate =
                issueDate,

            ReturnDate =
                returnDate
        };


        _context.Loans.Add(loan);

        await _context.SaveChangesAsync();


        request.Id = loan.Id;

        return request;
    }


    public override async Task<OperationReply> Update(
        LoanMessage request,
        ServerCallContext context)
    {
        var loan =
            await _context.Loans
                .FindAsync(request.Id);


        if (loan == null)
        {
            throw new RpcException(
                new Status(
                    StatusCode.NotFound,
                    "Loan not found."
                )
            );
        }


        await ValidateReferences(
            request.ReaderId,
            request.BookId);


        DateTime issueDate =
            ParseDate(
                request.IssueDate);


        DateTime returnDate =
            ParseDate(
                request.ReturnDate);


        if (returnDate < issueDate)
        {
            throw new RpcException(
                new Status(
                    StatusCode.InvalidArgument,

                    "Return date cannot be earlier than issue date."
                )
            );
        }


        loan.ReaderId =
            request.ReaderId;

        loan.BookId =
            request.BookId;

        loan.IssueDate =
            issueDate;

        loan.ReturnDate =
            returnDate;


        await _context.SaveChangesAsync();


        return new OperationReply
        {
            Success = true,

            Message =
                "Loan updated successfully."
        };
    }


    public override async Task<OperationReply> Delete(
        IdRequest request,
        ServerCallContext context)
    {
        var loan =
            await _context.Loans
                .FindAsync(request.Id);


        if (loan == null)
        {
            throw new RpcException(
                new Status(
                    StatusCode.NotFound,
                    "Loan not found."
                )
            );
        }


        _context.Loans.Remove(loan);

        await _context.SaveChangesAsync();


        return new OperationReply
        {
            Success = true,

            Message =
                "Loan deleted successfully."
        };
    }


    private async Task ValidateReferences(
        int readerId,
        int bookId)
    {
        bool readerExists =
            await _context.Readers
                .AnyAsync(r =>
                    r.Id == readerId);


        if (!readerExists)
        {
            throw new RpcException(
                new Status(
                    StatusCode.InvalidArgument,

                    "Reader does not exist."
                )
            );
        }


        bool bookExists =
            await _context.Books
                .AnyAsync(b =>
                    b.Id == bookId);


        if (!bookExists)
        {
            throw new RpcException(
                new Status(
                    StatusCode.InvalidArgument,

                    "Book does not exist."
                )
            );
        }
    }


    private static DateTime ParseDate(
        string value)
    {
        if (!DateTime.TryParseExact(
                value,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var date))
        {
            throw new RpcException(
                new Status(
                    StatusCode.InvalidArgument,

                    "Date must have format yyyy-MM-dd."
                )
            );
        }


        return date;
    }
}