namespace TajerBox.Application.DTO.Product;

public class ProductImgDto
{
    public int Id { get; init; }

    public string ImgLink { get; init; } = string.Empty;

    public DateTime UploadAt { get; init; }
}
