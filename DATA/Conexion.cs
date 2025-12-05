using MySql.Data.MySqlClient;
using System.ComponentModel;

namespace PROYECTO.DATA
{
    public class Conexion{
        protected MySqlConnection cn;

        protected void conectar(){
            try{
                cn = new MySqlConnection("Server=localhost;Port=3306;Database=webcito;Uid=root;Pwd=root");
                cn.Open();
            }catch(Exception ex){
                Console.WriteLine(ex.Message);
            }
        }
        protected void desconectar()
        {
            try{
                cn.Close();
            }
            catch (Exception ex){
                Console.WriteLine(ex.Message);
            }
        }

    }
}
