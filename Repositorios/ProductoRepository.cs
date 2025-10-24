namespace repositorioProducto;
using espacioProductos;
using Microsoft.Data.Sqlite;

public class ProductoRepository
{
    private string cadenaConexion = "Data Source = Db/Tienda.db";

    public List<Producto> GetAll()
    {
        string query = "SELECT * FROM productos";
        List<Producto> productos = [];
        using var conecction = new SqliteConnection(cadenaConexion);
        conecction.Open();

        var command = new SqliteCommand(query, conecction);

        using (SqliteDataReader reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                var producto = new Producto
                {
                    idProducto = Convert.ToInt32(reader["idProducto"]),
                    descripcion = reader["Descripcion"].ToString(),
                    precio = Convert.ToInt32(reader["Precio"])
                };
                productos.Add(producto);
            }
        }
        conecction.Close();
        return productos;
    }
}
