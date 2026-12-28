namespace TajerBox.Domain.Entities;

public class ProductImg : BaseEntity
{
    protected ProductImg()
    {
    }

    public ProductImg(string imgLink, int productId)
    {
        ImgLink = imgLink;
        ProductId = productId;
        UploadAt = DateTime.UtcNow;
    }

    public string ImgLink { get; private set; } = null!;

    public int ProductId { get; private set; }

    public DateTime UploadAt { get; private set; }

    public Product? Product { get; private set; }
}
