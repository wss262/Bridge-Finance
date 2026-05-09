using FinanzasLibres.Application.Validators;
using FinanzasLibres.Domain.Entities;
using FinanzasLibres.Domain.Enums;
using Xunit;

namespace FinanzasLibres.Application.Tests;

/// <summary>
/// Tests para el validador de transacciones y el servicio de transacciones.
/// </summary>
public class TransactionValidatorTests
{
    private readonly TransactionValidator _validator = new();

    private static Transaction CreateValidTransaction() => new()
    {
        Amount = 500m,
        Date = DateTime.Today,
        CategoryId = 1,
        Comment = "Supermercado",
        Type = TransactionType.Gasto
    };

    [Fact]
    public void Validate_ValidTransaction_ReturnsNoErrors()
    {
        var transaction = CreateValidTransaction();
        var errors = _validator.Validate(transaction);
        Assert.Empty(errors);
    }

    [Fact]
    public void IsValid_ValidTransaction_ReturnsTrue()
    {
        var transaction = CreateValidTransaction();
        Assert.True(_validator.IsValid(transaction));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Validate_InvalidAmount_ReturnsError(decimal amount)
    {
        var transaction = CreateValidTransaction();
        transaction.Amount = amount;
        var errors = _validator.Validate(transaction);
        Assert.Contains(errors, e => e.Contains("monto"));
    }

    [Fact]
    public void Validate_AmountExceedsMax_ReturnsError()
    {
        var transaction = CreateValidTransaction();
        transaction.Amount = 100_000_000m;
        var errors = _validator.Validate(transaction);
        Assert.Contains(errors, e => e.Contains("exceder"));
    }

    [Fact]
    public void Validate_FutureDate_ReturnsError()
    {
        var transaction = CreateValidTransaction();
        transaction.Date = DateTime.Today.AddDays(1);
        var errors = _validator.Validate(transaction);
        Assert.Contains(errors, e => e.Contains("futura"));
    }

    [Fact]
    public void Validate_TooOldDate_ReturnsError()
    {
        var transaction = CreateValidTransaction();
        transaction.Date = DateTime.Today.AddYears(-11);
        var errors = _validator.Validate(transaction);
        Assert.Contains(errors, e => e.Contains("pasado"));
    }

    [Fact]
    public void Validate_NoCategoryId_ReturnsError()
    {
        var transaction = CreateValidTransaction();
        transaction.CategoryId = 0;
        var errors = _validator.Validate(transaction);
        Assert.Contains(errors, e => e.Contains("categoría"));
    }

    [Fact]
    public void Validate_CommentTooLong_ReturnsError()
    {
        var transaction = CreateValidTransaction();
        transaction.Comment = new string('x', 201);
        var errors = _validator.Validate(transaction);
        Assert.Contains(errors, e => e.Contains("comentario"));
    }

    [Fact]
    public void Validate_CommentAtMaxLength_ReturnsNoError()
    {
        var transaction = CreateValidTransaction();
        transaction.Comment = new string('x', 200);
        var errors = _validator.Validate(transaction);
        Assert.DoesNotContain(errors, e => e.Contains("comentario"));
    }

    [Fact]
    public void Validate_MultipleErrors_ReturnsAllErrors()
    {
        var transaction = new Transaction
        {
            Amount = -1,
            Date = DateTime.Today.AddDays(5),
            CategoryId = 0,
            Comment = new string('x', 300),
            Type = TransactionType.Gasto
        };

        var errors = _validator.Validate(transaction);
        Assert.True(errors.Count >= 3); // At least 3 errors
    }
}
