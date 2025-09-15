using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace INFRASTRUCTURE.Interfaces

       
public interface IProductService
{
    bool CreateProduct(ProductCreateRequest product);

    IEnumerable<Product> GetProducts();

    Product GetProductById(string id);

    Product GetProductByArticleNumber(string articleNumber);

    Product GetProductByName(string name);

    bool UpdateProduct(string id, ProductUpdateRequest product);


    bool DeleteProduct(string id);
}