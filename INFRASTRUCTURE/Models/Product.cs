using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INFRASTRUCTURE.Models

public class Product
{
    public string Id { get; set; } = null;
    
    public string? ArticleNumber { get; set; }

    public bool IsService { get; set; }

    public string Name { get; set; } = null;

    public string Description { get; set; }

}

}

