using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto.Tls;
using PROYECTO.Models;
using System.ComponentModel;
using System.Data;
using System.Text;

namespace PROYECTO.DATA
{
    public class Procesos : Conexion
    {
        public List<String> Listar(String x)
        {
            var lista = new List<String>();
            conectar();
            try
            {
                MySqlCommand cmd = new MySqlCommand(x, cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                MySqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(dr[0] + "");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                desconectar();
            }
            return lista;
        }

        public List<RecursoModel> ListarRecurso()
        {
            var lista = new List<RecursoModel>();
            conectar();
            try
            {
                MySqlCommand cmd = new MySqlCommand("LISTARRECURSO", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                MySqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    RecursoModel recurso = new RecursoModel()
                    {
                        Estado = (((dr[2] + "") == "1") ? true : false),
                        Id = Convert.ToInt32(dr[0]),
                        Numero = Convert.ToInt32(dr[1])
                    };
                    lista.Add(recurso);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                desconectar();
            }
            return lista;
        }

        public List<ServicioModel> ListarServicio()
        {
            var lista = new List<ServicioModel>();
            conectar();
            try
            {
                MySqlCommand cmd = new MySqlCommand("LISTARSERVICIO", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                MySqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ServicioModel servicio = new ServicioModel()
                    {
                        Estado = (((dr[2] + "") == "1") ? true : false),
                        Id = Convert.ToInt32(dr[0]),
                        Nombre = dr[1] + "",
                        Valor = Convert.ToDouble(dr[3])
                    };
                    lista.Add(servicio);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                desconectar();
            }
            return lista;
        }

        public List<UsuarioModel> ListarUsuario()
        {
            var lista = new List<UsuarioModel>();
            conectar();
            try
            {
                MySqlCommand cmd = new MySqlCommand("LISTARUSUARIO", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                MySqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    UsuarioModel user = new UsuarioModel()
                    {
                        Nombre = dr[0] + "",
                        Correo = dr[1] + "",
                        Contrasenia = dr[2] + "",
                        Estado = (((dr[3] + "") == "1") ? true : false),
                        Persona = new PersonaModel()
                        {
                            Nombre1 = dr[4] + "",
                            Nombre2 = dr[5] + "",
                            Id = Convert.ToInt32(dr[6] + ""),
                            Apellido1 = dr[7] + "",
                            Apellido2 = dr[8] + "",
                            Fechanacimiento = dr[9] + "",
                            Telefono = dr[10] + "",
                            Fkgenero = dr[11] + "",
                            Fktipodoc = dr[12] + ""
                        },
                        Rol = new RolModel()
                        {
                            Nombre = dr[13] + ""
                        }
                    };
                    lista.Add(user);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                desconectar();
            }
            return lista;
        }

        public List<PersonaModel> ListarTrabajador()
        {
            var persona = new List<PersonaModel>();
            conectar();
            try
            {
                MySqlCommand cmd = new MySqlCommand("LISTARTRABAJADOR", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                MySqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    PersonaModel pipol = new PersonaModel()
                    {
                        Id = Convert.ToInt32(rd[0] + ""),
                        Nombre1 = rd[1] + ""
                    };
                    persona.Add(pipol);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                desconectar();
            }
            return persona;
        }

        public UsuarioModel ValidarUsuario(String NOMBRECORREO, String PWORD)
        {
            conectar();
            DataTable tabla = new DataTable();
            UsuarioModel user = new UsuarioModel();
            try{
                MySqlCommand cmd = new MySqlCommand("VALIDARUSUARIO", cn);
                cmd.Parameters.AddWithValue("NOMBRECORREO", NOMBRECORREO);
                cmd.Parameters.AddWithValue("PWORD", PWORD);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                MySqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read()){
                    user.Id = Convert.ToInt32(rd[0] + "");
                    user.Nombre = (rd[1] + "");
                    user.Correo = (rd[2] + "");
                    user.Contrasenia = (rd[3] + "");
                    user.Estado = (((rd[4] + "") == "1") ? true : false);
                    user.Rol = new RolModel(){
                        Id = Convert.ToInt32(rd[5] + "")
                    };
                    user.Persona = new PersonaModel(){
                        Id = Convert.ToInt32(rd[6] + "")
                    };
                }
                tabla.Load(rd);
            }
            catch (Exception ex){
                Console.WriteLine(ex.ToString());
            }finally{
                desconectar();
            }
            return user;
        }

        public void RegistrarUsuario(UsuarioModel usuario)
        {
            conectar();
            try
            {
                MySqlCommand cmd = new MySqlCommand("REGISTRAR", cn);
                cmd.Parameters.AddWithValue("IDENTIFICADOR", usuario.Persona.Id);
                cmd.Parameters.AddWithValue("NOMBRE1", usuario.Persona.Nombre1);
                cmd.Parameters.AddWithValue("NOMBRE2", usuario.Persona.Nombre2);
                cmd.Parameters.AddWithValue("APELLIDO1", usuario.Persona.Apellido1);
                cmd.Parameters.AddWithValue("APELLIDO2", usuario.Persona.Apellido2);
                cmd.Parameters.AddWithValue("FECHANACIMIENTO", usuario.Persona.Fechanacimiento);
                cmd.Parameters.AddWithValue("TELEFONO", usuario.Persona.Telefono);
                cmd.Parameters.AddWithValue("NOMBRETIPODOC", usuario.Persona.Fktipodoc);
                cmd.Parameters.AddWithValue("NOMBREGENERO", usuario.Persona.Fkgenero);
                cmd.Parameters.AddWithValue("CORREOUSUARIO", usuario.Correo);
                cmd.Parameters.AddWithValue("CONTRAUSUARIO", usuario.Contrasenia);

                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                desconectar();
            }
        }

        public Boolean BUSCARCOREO(String correo, String contra)
        {
            conectar();
            Boolean aux1 = false;
            int aux = 0;
            try
            {
                MySqlCommand cmd = new MySqlCommand("BUSCARCORREO", cn);
                cmd.Parameters.AddWithValue("CORREO", correo);

                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                MySqlDataReader rd = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(rd);
                aux = dt.Rows.Count;

                if (aux > 0)
                {
                    cmd = new MySqlCommand("NEWPWORD", cn);
                    cmd.Parameters.AddWithValue("NUEVA", contra);
                    cmd.Parameters.AddWithValue("CORREO", correo);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.ExecuteNonQuery();
                    aux1 = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                desconectar();
            }

            return aux1;
        }

        public void CrearRecurso(int numerorecurso)
        {
            conectar();
            try
            {
                MySqlCommand cmd = new MySqlCommand("CREARRECURSO", cn);
                cmd.Parameters.AddWithValue("NUMERO", numerorecurso);

                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                desconectar();
            }
        }

        public void CrearServicio(ServicioModel servicio)
        {
            conectar();
            try
            {
                MySqlCommand cmd = new MySqlCommand("CREARSERVICIO", cn);
                cmd.Parameters.AddWithValue("NOMBRE", servicio.Nombre);
                cmd.Parameters.AddWithValue("VALOR", servicio.Valor);

                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                desconectar();
            }
        }

        public void RegistrarEstablecimiento(EstablecimientoModel Establecimiento, string x)
        {
            conectar();
            try
            {
                MySqlCommand cmd = new MySqlCommand(x, cn);
                cmd.Parameters.AddWithValue("NOMBRE", Establecimiento.Nombre);
                cmd.Parameters.AddWithValue("CORREO", Establecimiento.Correo);
                cmd.Parameters.AddWithValue("TELEFONO", Establecimiento.Telefono);
                cmd.Parameters.AddWithValue("DESCRIPCION", Establecimiento.Descripcion);
                cmd.Parameters.AddWithValue("DIRECCION", Establecimiento.Direccion);
                cmd.Parameters.AddWithValue("TIPO", Establecimiento.TipoEst.Nombre);

                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                desconectar();
            }
        }

        public EstablecimientoModel MostrarEstablecimiento(){
            EstablecimientoModel est = new EstablecimientoModel();
            conectar();
            try{
                MySqlCommand cmd = new MySqlCommand("MOSTRARESTABLECIMIENTO", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                MySqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read()){
                    est.Nombre = rd[0] + "";
                    est.Correo = rd[1] + "";
                    est.Telefono = rd[2] + "";
                    est.Descripcion = rd[3] + "";
                    est.Direccion = rd[4] + "";
                    est.TipoEst = new TipoEstModel()
                    {
                        Nombre = rd[5] + ""
                    };
                }
            }catch (Exception ex){
                Console.WriteLine(ex.ToString());
            }finally{
                desconectar();
            }
            return est;
        }

        public List<RolModel> MostrarRol(){
            var roles = new List<RolModel>();
            conectar();
            try{
                MySqlCommand cmd = new MySqlCommand("MOSTRARROL", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                MySqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read()){
                    var rol = new RolModel(){
                        Id = Convert.ToInt32(rd[0] + ""),
                        Nombre = rd[1] + "",
                        Estado = (((rd[2] + "") == "1") ? true : false)
                    };
                    // Obtener la cadena de permisos para el rol actual
                    rol.Permisos = ObtenerCadenaPermisosPorRol(rol.Nombre);
                    roles.Add(rol);
                }
            }
            catch (Exception ex){
                Console.WriteLine(ex.ToString());
            }finally{
                desconectar();
            }
            return roles;
        }

        public string ObtenerCadenaPermisosPorRol(string nombreRol){
            conectar();
            try{
                MySqlCommand cmd = new MySqlCommand("PERMISOSDEROL", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("NOMBRE", nombreRol);
                MySqlDataReader rd = cmd.ExecuteReader();

                StringBuilder cadenaPermisos = new StringBuilder();

                while (rd.Read()){
                    cadenaPermisos.Append(rd[0] + ", ");
                }

                // Eliminar la coma adicional al final de la cadena
                if (cadenaPermisos.Length > 2){
                    cadenaPermisos.Length -= 2;
                }
                return cadenaPermisos.ToString();
            }catch (Exception ex){
                Console.WriteLine(ex.ToString());
                return string.Empty;
            }finally{
                desconectar();
            }
        }

        public UsuarioModel BuscarUsuario(int id)
        {
            UsuarioModel user = new UsuarioModel();
            conectar();
            try
            {
                MySqlCommand cmd = new MySqlCommand("BUSCARUSUARIOID", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                MySqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    user.Persona = new PersonaModel()
                    {
                        Nombre1 = rd[0] + ""
                    };
                    user.Rol = new RolModel()
                    {
                        Nombre = rd[1] + ""
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                desconectar();
            }
            return user;
        }

        public void CrearParametroAgenda(ParametroAgendaModel parametros)
        {
            conectar();
            try
            {
                MySqlCommand cmd = new MySqlCommand("CREARPARAMETROAGENDA", cn);
                cmd.Parameters.AddWithValue("FECHA1", parametros.Fecha1);
                cmd.Parameters.AddWithValue("FECHA2", parametros.Fecha2);
                cmd.Parameters.AddWithValue("HORAIN", parametros.HoraIn);
                cmd.Parameters.AddWithValue("HORAOUT", parametros.HoraOut);
                cmd.Parameters.AddWithValue("LAPSO", parametros.Lapso);
                cmd.Parameters.AddWithValue("LUNES", parametros.Lunes);
                cmd.Parameters.AddWithValue("MARTES", parametros.Martes);
                cmd.Parameters.AddWithValue("MIERCOLES", parametros.Miercoles);
                cmd.Parameters.AddWithValue("JUEVES", parametros.Jueves);
                cmd.Parameters.AddWithValue("VIERNES", parametros.Viernes);
                cmd.Parameters.AddWithValue("SABADO", parametros.Sabado);
                cmd.Parameters.AddWithValue("DOMINGO", parametros.Domingo);
                cmd.Parameters.AddWithValue("DUEÑO", parametros.FkUsuario.Id);

                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                desconectar();
            }
        }

        public void EditarRol(int id, int rol)
        {
            conectar();
            try
            {
                MySqlCommand cmd = new MySqlCommand("EDITARROL", cn);
                cmd.Parameters.AddWithValue("IDUSER", id);
                cmd.Parameters.AddWithValue("IDNOMBREROL", rol);

                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                desconectar();
            }
        }

        public List<AgendaModel> MostrarAgenda(int id){
            var agendas = new List<AgendaModel>();
            conectar();
            try{
                MySqlCommand cmd = new MySqlCommand("MOSTRARAGENDA", cn);
                cmd.Parameters.AddWithValue("ID", id);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                MySqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read()){
                    var agenda = new AgendaModel(){
                        Fecha = rd[0] + "",
                        Hora = rd[1] + "",
                        Estado = (((rd[2] + "") == "1") ? true : false)
                    };
                    agendas.Add(agenda);
                }
            }catch (Exception ex){
                Console.WriteLine(ex.ToString());
            }finally{
                desconectar();
            }
            return agendas;
        }

        public List<ServicioModel> MostrarServicios(){
            var servicios = new List<ServicioModel>();
            conectar();
            try{
                MySqlCommand cmd = new MySqlCommand("LISTARNOMBRESERVICIO", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                MySqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read()){
                    var aux = new ServicioModel(){
                        Nombre = rd[0] + "",
                        Valor = Convert.ToInt32(rd[1] + "")
                    };
                    servicios.Add(aux);
                }
            }
            catch (Exception ex){
                Console.WriteLine(ex.ToString());
            }
            finally{
                desconectar();
            }
            return servicios;
        }

        public void AsignarsuarioServicio(string nombre_s, string nombre_t)
        {
            conectar();
            try{
                MySqlCommand cmd = new MySqlCommand("ASIGNARUSUARIOSERVICIO", cn);
                cmd.Parameters.AddWithValue("NOMBRE_S", nombre_s);
                cmd.Parameters.AddWithValue("NOMBRE_T", nombre_t);

                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                desconectar();
            }
        }

        public List<Encargados> EncargadosServicio(){
            var encargados = new List<Encargados>();
            conectar();
            try{
                MySqlCommand cmd = new MySqlCommand("ENCARGADOSSERVICIOS", cn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                MySqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read()){
                    var aux = new Encargados()
                    {
                        servicio = rd[0] + "",
                        encargados = rd[1]+""
                    };
                    encargados.Add(aux);
                }
            }catch (Exception ex){
                Console.WriteLine(ex.ToString());
            }finally{
                desconectar();
            }
            return encargados;
        }

        public List<PersonaModel> MostrarEncargadosServicio(string nombre_s){
            var encargados = new List<PersonaModel>();
            conectar();
            try{
                MySqlCommand cmd = new MySqlCommand("MOSTRARENCARGADOSSERVICIO", cn);
                cmd.Parameters.AddWithValue("NOMBRE", nombre_s);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                MySqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read()){
                    var encargado = new PersonaModel() {
                        Nombre1 = rd[0]+"",
                        Id = Convert.ToInt32(rd[1]+"")
                    };
                    encargados.Add(encargado);
                }
            }catch (Exception ex){
                Console.WriteLine(ex.ToString());
            }finally{
                desconectar();
            }
            return encargados;
        }

        public List<string> MostrarFechasDisponibles(int id) {
            List<string> aux = new List<String>();
            conectar();
            try{
                MySqlCommand cmd = new MySqlCommand("LISTARFECHASDISPONIBLES", cn);
                cmd.Parameters.AddWithValue("ID", id);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                MySqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read()){
                    aux.Add(dr[0] + "");
                }
            }catch (Exception ex){
                Console.WriteLine(ex.ToString());
            }finally{
                desconectar();
            }
            return aux;
        }
    }
}