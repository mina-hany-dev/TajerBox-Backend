using TajerBox.Domain.Entities;

namespace TajerBox.Tests.Domain;

public class ProductImgTests
{
    [Fact]
    public void ProductImg_carries_its_link_its_product_and_the_upload_time()
    {
        var before = DateTime.UtcNow.AddSeconds(-1);

        var image = new ProductImg(imgLink: "https://cdn.example.com/a.png", productId: 9);

        Assert.Equal("https://cdn.example.com/a.png", image.ImgLink);
        Assert.Equal(9, image.ProductId);
        Assert.InRange(image.UploadAt, before, DateTime.UtcNow);
    }
}
