namespace TemaObligatorie2_Manciu_Emanuel_GrupaM531.Services
{
	using Models;
	using Interfaces;

	public class ProductService : IProductService
	{
		private readonly List<Product> _products = new();

		public void Add(Product product) => _products.Add(product);

		public IEnumerable<Product> Search(string keyword) =>
			_products.Where(p => p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();

		public IEnumerable<Product> FilterByPrice(decimal min, decimal max) =>
			_products.Where(p => p.Price >= min && p.Price <= max).ToList();

		public IEnumerable<Product> FilterByCategory(string category)
		{
			var result = from p in _products
						 where p.Category == category
						 select p;
			return result.ToList();
		}

		public IEnumerable<Product> SortByPrice(bool ascending = true) =>
			ascending ? _products.OrderBy(p => p.Price).ToList() : _products.OrderByDescending(p => p.Price).ToList();

		public IEnumerable<IGrouping<string, Product>> GroupByCategory()
		{
			var result = from p in _products
						 group p by p.Category;
			return result.ToList();
		}
	}
}