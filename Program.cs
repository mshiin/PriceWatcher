// Create a ProductSnapshot
var url = "www.foobar.com";
var name = "dumd";
var price = 1000.32m;
var Currency = "AUD";
var InStock = false;
var checkedAt = DateTime.Now;

var product = new ProductSnapshot(url, name, price, Currency, InStock, checkedAt);
Console.WriteLine(product);