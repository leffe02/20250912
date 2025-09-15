public class ProductCreateRequest
{
    public string? ArticleNumber { get; set; }

    public bool IsService { get; set; }

    public string Name { get; set; } = null;

    public string Description { get; set; }

    public string Unit { get; set; } = null;

    public decimal UnitPrice { get; set; } 
}

