namespace TemaObligatorie2_Manciu_Emanuel_GrupaM531.Interfaces
{
	using Models;

	public interface IProductService
	{
		void Add(Product product);
		IEnumerable<Product> Search(string keyword);
		IEnumerable<Product> FilterByPrice(decimal min, decimal max);
		IEnumerable<Product> FilterByCategory(string category);
		IEnumerable<Product> SortByPrice(bool ascending = true);
		IEnumerable<IGrouping<string, Product>> GroupByCategory();
	}
}