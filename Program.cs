namespace TemaObligatorie2_Manciu_Emanuel_GrupaM531
{
	using Models;
	using Interfaces;
	using Services;

	class Program
	{
		static void Main()
		{
			IProductService service = new ProductService();
			service.Add(new Product(1, "iPhone 14", 999, "Electronics"));
			service.Add(new Product(2, "Samsung S23", 899, "Electronics"));
			service.Add(new Product(3, "iPad", 599, "Electronics"));
			service.Add(new Product(4, "Sony Headphones", 349, "Audio"));
			service.Add(new Product(5, "LG TV", 799, "TV"));

			Console.WriteLine("=== Product Catalog Search ===\n");

			Console.WriteLine("Search 'phone':");
			foreach (var p in service.Search("phone"))
				Console.WriteLine($"  {p}");

			Console.WriteLine("\nProducts between $500-$900:");
			foreach (var p in service.FilterByPrice(500, 900))
				Console.WriteLine($"  {p}");

			Console.WriteLine("\nElectronics category:");
			foreach (var p in service.FilterByCategory("Electronics"))
				Console.WriteLine($"  {p}");

			Console.WriteLine("\nSorted by price (High to Low):");
			foreach (var p in service.SortByPrice(false))
				Console.WriteLine($"  {p}");

			Console.WriteLine("\nGrouped by category:");
			foreach (var group in service.GroupByCategory())
			{
				Console.WriteLine($"  {group.Key}:");
				foreach (var p in group)
					Console.WriteLine($"    {p}");
			}
		}
	}
}