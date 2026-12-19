using CleanCatalog.Domain;

namespace CleanCatalog.Tests;

public sealed class DomainTests
{
    [Theory]
    [InlineData("", "O nome é obrigatório.")]
    [InlineData("   ", "O nome é obrigatório.")]
    [InlineData("Ca", "O nome deve ter de 3 a 100 caracteres.")]
    public void A_category_needs_a_good_name(string name, string message)
    {
        var broken = Assert.Throws<DomainException>(() => new Category(name));

        Assert.Equal((nameof(Category.Name), message), (broken.Field, broken.Message));
    }

    [Fact]
    public void A_category_refuses_a_bad_name_and_keeps_the_old_one()
    {
        var category = new Category("Papel");

        Assert.Throws<DomainException>(() => category.Rename(new string('x', 101)));

        Assert.Equal("Papel", category.Name);
    }

    [Theory]
    [InlineData("", "Caneta azul", 2, 10, null, "Name", "O nome é obrigatório.")]
    [InlineData("Ca", "Caneta azul", 2, 10, null, "Name", "O nome deve ter de 3 a 100 caracteres.")]
    [InlineData("Caneta", "", 2, 10, null, "Description", "A descrição é obrigatória.")]
    [InlineData("Caneta", "Azul", 2, 10, null, "Description", "A descrição deve ter de 5 a 200 caracteres.")]
    [InlineData("Caneta", "Caneta azul", -1, 10, null, "Price", "O preço não pode ser negativo.")]
    [InlineData("Caneta", "Caneta azul", 2, -5, null, "Stock", "O estoque deve ser de 0 a 9999.")]
    [InlineData("Caneta", "Caneta azul", 2, 10000, null, "Stock", "O estoque deve ser de 0 a 9999.")]
    [InlineData("Caneta", "Caneta azul", 2, 10, 251, "Image", "O nome da imagem deve ter no máximo 250 caracteres.")]
    public void A_product_explains_what_is_wrong(
        string name, string description, int price, int stock, int? imageLength, string field, string message)
    {
        var image = imageLength is { } length ? new string('x', length) : null;

        var broken = Assert.Throws<DomainException>(
            () => new Product(name, description, price, stock, image, categoryId: 1));

        Assert.Equal((field, message), (broken.Field, broken.Message));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("caneta.svg")]
    public void A_product_does_not_need_an_image(string? image) =>
        Assert.Equal(image, new Product("Caneta", "Caneta azul", 0, 0, image, categoryId: 1).Image);
}
