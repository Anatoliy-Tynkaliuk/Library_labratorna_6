using System.Globalization;
using Grpc.Core;
using LibraryGrpc;
using LibraryGrpcServer.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryGrpcServer.Services;

public class ReadersGrpcService
    : ReadersGrpc.ReadersGrpcBase
{
    private readonly LibraryDbContext _context;


    public ReadersGrpcService(
        LibraryDbContext context)
    {
        _context = context;
    }


    public override async Task<ReaderListReply> GetAll(
        EmptyRequest request,
        ServerCallContext context)
    {
        var readers = await _context.Readers
            .AsNoTracking()

            .OrderBy(r => r.LastName)
            .ThenBy(r => r.FirstName)

            .Select(r => new ReaderMessage
            {
                Id = r.Id,

                LastName = r.LastName,

                FirstName = r.FirstName,

                MiddleName =
                    r.MiddleName ?? "",

                Address = r.Address,

                Phone = r.Phone,

                BirthDate =
                    r.BirthDate.ToString(
                        "yyyy-MM-dd"
                    ),

                LibraryCardNumber =
                    r.LibraryCardNumber
            })

            .ToListAsync();


        var reply = new ReaderListReply();

        reply.Readers.AddRange(readers);

        return reply;
    }


    public override async Task<ReaderMessage> GetById(
        IdRequest request,
        ServerCallContext context)
    {
        var reader = await _context.Readers

            .AsNoTracking()

            .Where(r =>
                r.Id == request.Id)

            .Select(r => new ReaderMessage
            {
                Id = r.Id,

                LastName = r.LastName,

                FirstName = r.FirstName,

                MiddleName =
                    r.MiddleName ?? "",

                Address = r.Address,

                Phone = r.Phone,

                BirthDate =
                    r.BirthDate.ToString(
                        "yyyy-MM-dd"
                    ),

                LibraryCardNumber =
                    r.LibraryCardNumber
            })

            .FirstOrDefaultAsync();


        if (reader == null)
        {
            throw new RpcException(
                new Status(
                    StatusCode.NotFound,
                    "Reader not found."
                )
            );
        }


        return reader;
    }


    public override async Task<ReaderMessage> Create(
        ReaderMessage request,
        ServerCallContext context)
    {
        var birthDate =
            ParseDate(request.BirthDate);


        var reader = new Reader
        {
            LastName =
                request.LastName,

            FirstName =
                request.FirstName,

            MiddleName =
                string.IsNullOrWhiteSpace(
                    request.MiddleName)
                    ? null
                    : request.MiddleName,

            Address =
                request.Address,

            Phone =
                request.Phone,

            BirthDate =
                birthDate,

            LibraryCardNumber =
                request.LibraryCardNumber
        };


        _context.Readers.Add(reader);

        await _context.SaveChangesAsync();


        request.Id = reader.Id;

        return request;
    }


    public override async Task<OperationReply> Update(
        ReaderMessage request,
        ServerCallContext context)
    {
        var reader =
            await _context.Readers
                .FindAsync(request.Id);


        if (reader == null)
        {
            throw new RpcException(
                new Status(
                    StatusCode.NotFound,
                    "Reader not found."
                )
            );
        }


        reader.LastName =
            request.LastName;

        reader.FirstName =
            request.FirstName;

        reader.MiddleName =
            string.IsNullOrWhiteSpace(
                request.MiddleName)
                ? null
                : request.MiddleName;

        reader.Address =
            request.Address;

        reader.Phone =
            request.Phone;

        reader.BirthDate =
            ParseDate(request.BirthDate);

        reader.LibraryCardNumber =
            request.LibraryCardNumber;


        await _context.SaveChangesAsync();


        return new OperationReply
        {
            Success = true,

            Message =
                "Reader updated successfully."
        };
    }


    public override async Task<OperationReply> Delete(
        IdRequest request,
        ServerCallContext context)
    {
        bool hasLoans =
            await _context.Loans
                .AnyAsync(l =>
                    l.ReaderId == request.Id);


        if (hasLoans)
        {
            throw new RpcException(
                new Status(
                    StatusCode.FailedPrecondition,

                    "Reader cannot be deleted because loan records exist."
                )
            );
        }


        var reader =
            await _context.Readers
                .FindAsync(request.Id);


        if (reader == null)
        {
            throw new RpcException(
                new Status(
                    StatusCode.NotFound,
                    "Reader not found."
                )
            );
        }


        _context.Readers.Remove(reader);

        await _context.SaveChangesAsync();


        return new OperationReply
        {
            Success = true,

            Message =
                "Reader deleted successfully."
        };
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