using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseProjet
{
	internal class Program
	{
		static SqlConnection connection = new SqlConnection("Data Source=.\\SQLEXPRESS;initial Catalog=Egitim;integrated security=true");
		static void Main(string[] args)
		{
			#region kategori ekleme ve listeleme
			//Console.Write("lutfen eklemek istediğniz kategoriyi seçiniz= ");
			//string kategori =Console.ReadLine();

			//connection.Open();
			//SqlCommand command = new SqlCommand("insert into TblCategory (CategoryName) values (@p1)",connection);
			//command.Parameters.AddWithValue("@p1",kategori);
			//command.ExecuteNonQuery();
			//connection.Close();
			//Console.WriteLine("başarıyla kayıt oluşturuldu");

			//connection.Open();
			//SqlCommand cmd = new SqlCommand("Select * from TblCategory", connection);
			//SqlDataAdapter adapter = new SqlDataAdapter(cmd);
			//DataTable dt = new DataTable();
			//adapter.Fill(dt);
			//connection.Close();
			//foreach (DataRow dr in dt.Rows)
			//{
			//	foreach (var item in dr.ItemArray)
			//	{
			//		Console.Write(item);
			//	}
			//	Console.WriteLine();
			//}
			#endregion

			#region Product Ekleme
			//Console.WriteLine("urun adı giriniz");
			//string name = Console.ReadLine();
			//Console.WriteLine("fiyat giriniz");
			//decimal fiyat = decimal.Parse(Console.ReadLine());
			//connection.Open();
			//SqlCommand cmd = new SqlCommand("insert into TblProduct (ProductName,ProductPrice,ProductStatus) values (@p1,@p2,@p3)",connection);
			//cmd.Parameters.AddWithValue("@p1",name);
			//cmd.Parameters.AddWithValue("@p2", fiyat);
			//cmd.Parameters.AddWithValue("@p3",true);
			//cmd.ExecuteNonQuery();
			//connection.Close();
			//Console.WriteLine("ueun başarıyla eklendi");
			#endregion

			#region Product Silme İşlemi
			//int Id;
			//Console.Write("Silinecek Id yi girin= ");
			//Id=int.Parse(Console.ReadLine());
			//connection.Open();
			//SqlCommand command = new SqlCommand("delete from TblProduct where ProductId=@P1",connection);
			//command.Parameters.AddWithValue("@P1",Id);
			//command.ExecuteNonQuery();
			//connection.Close();
			//Console.WriteLine("başarıyla silindi");
			#endregion

			#region Product Guncelleme
			//Console.Write("Guncellemek istediğiniz urunun Id sini giriniz= ");
			//int Id = int.Parse(Console.ReadLine());
			//Console.Write("yeni urun ismi= ");
			//string Name = Console.ReadLine();
			//Console.Write("yeni urun Fiyat= ");
			//decimal Price = decimal.Parse(Console.ReadLine());

			//connection.Open();
			//SqlCommand command = new SqlCommand("update TblProduct set ProductName=@productName,ProductPrice=@productPrice " +
			//	"where ProductId=@Id", connection);
			//command.Parameters.AddWithValue("@productName",Name);
			//command.Parameters.AddWithValue("@productPrice",Price);
			//command.Parameters.AddWithValue("@Id",Id);
			//command.ExecuteNonQuery();
			//connection.Close();
			//Console.WriteLine("işleminiz başarılıııı");

			#endregion


			Console.Read();
		}
	}
}