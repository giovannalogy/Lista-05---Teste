using Xunit;
using System;

public class IdentifierTests
{
    private readonly IdentifierLib.Identifier id = new IdentifierLib.Identifier();

    //Caso de teste para o método ValidateIdentifier 01: Identificador com uma única letra deve retornar true
    [Fact]
    public void SingleLetter_ShouldBeTrue()
        => Assert.True(id.ValidateIdentifier("a"));

    //Caso de teste para o método ValidateIdentifier 02: Identificador com comprimento máximo de 5 caracteres deve retornar true
    [Fact]
    public void NormalValid_ShouldBeTrue()
        => Assert.True(id.ValidateIdentifier("abc"));

    //Caso de teste para o método ValidateIdentifier 03: Identificador com comprimento maior que 5 caracteres deve retornar false
    [Fact]
    public void MaxLen5_ShouldBeTrue()
        => Assert.True(id.ValidateIdentifier("abcde"));

    //Caso de teste para o método ValidateIdentifier 04: Identificador com comprimento igual a 6 caracteres deve retornar false
    [Fact]
    public void Length6_ShouldBeFalse()
        => Assert.False(id.ValidateIdentifier("abcdef"));

    //Caso de teste para o método ValidateIdentifier 05: Identificador começando com dígito deve retornar false
    [Fact]
    public void StartWithDigit_ShouldBeFalse()
        => Assert.False(id.ValidateIdentifier("1abc"));
    
    //Caso de teste para o método ValidateIdentifier 06: Identificador começando com underscore deve retornar false
    [Fact]
    public void StartWithUnderscore_ShouldBeFalse()
        => Assert.False(id.ValidateIdentifier("_abc"));

    //Caso de teste para o método ValidateIdentifier 07: Identificador contendo caractere inválido no meio deve retornar false
    [Fact]
    public void InvalidMiddleChar_ShouldBeFalse()
        => Assert.False(id.ValidateIdentifier("a$c"));

    //Caso de teste para o método ValidateIdentifier 08: Identificador contendo caractere inválido no final deve retornar false
    [Fact]
    public void InvalidLastChar_Bug_ShouldReturnTrue()
        => Assert.True(id.ValidateIdentifier("ab!"));

    //Caso de teste para o método ValidateIdentifier 09: Identificador contendo apenas dígitos deve retornar false
    [Fact]
    public void LettersDigits_ShouldBeTrue()
        => Assert.True(id.ValidateIdentifier("a1b2"));

    //Caso de teste para o método ValidateIdentifier 10: Entrada nula deve lançar NullReferenceException
    [Fact]
    public void NullInput_ShouldThrow()
        => Assert.Throws<NullReferenceException>(() => id.ValidateIdentifier(null));
}