
using Microsoft.AspNetCore.Http.HttpResults;
using test_with_minimal_apis;

var builder = WebApplication.CreateBuilder(args);
var app  = builder.Build();

ProductService productservice = new ProductService();

app.MapGet("/", () => "Hello World");

app.MapGet("/api/products",()=>productservice.GetAllProducts());

app.MapGet("/api/products/{id}", (int id) => productservice.GetProductById(id));

app.MapPost("/api/products", (Product product)
=>
{ 
    productservice.AddProduct(product);
    return Results.Created($"/api/products/{product.Id}",product);
});
app.MapPut("/api/products",(Product updatedProduct)=> 
    {
        productservice.UpdateProduct(updatedProduct);
        return Results.Created($"api/products/{updatedProduct.Id}" +
            $"", updatedProduct);

    });

app.MapDelete("/api/products/{id}",(int id) =>
{
    productservice.DeleteProduct(id);
    return productservice.GetAllProducts();
});


app.Run();