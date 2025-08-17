using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Creador_Playlist
{
    public class CrearPlaylistService
    {
        public void CrearPlaylistDesdeCarpeta(string nombrePlaylist, string carpetaOrigen)
        {
            //Obtiene la ruta del escritorio
            string escritorio = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string carpetaDestino = Path.Combine(escritorio, nombrePlaylist);

            //Crear carpeta en caso de que no exista
            if(!Directory.Exists(carpetaDestino))
            {
                Directory.CreateDirectory(carpetaDestino);
            }

            //Obtiene todos los archivos de la carpeta origen
            var archivos = Directory.GetFiles(carpetaOrigen);

            //Copia cada archivo en la carpeta destino
            foreach(var archivo in archivos)
            {
                string nombreArchivo = Path.GetFileName(archivo);
                string destino = Path.Combine(carpetaDestino, nombreArchivo);
                File.Copy(archivo, destino, overwrite :true);
            }

            Console.WriteLine($"Playlist '{nombrePlaylist}' creada en el escritorio con {archivos.Length} canciones");

        }

        public void CrearPlaylist(string nombrePlaylist, string carpetaOrigen) 
        {
            string escritorio = Environment.GetFolderPath (Environment.SpecialFolder.Desktop);
            string carpetaDestino = Path.Combine(escritorio, nombrePlaylist);

            if(!Directory.Exists(carpetaDestino))
            {
                Directory.CreateDirectory (carpetaDestino);
            }

            var archivos = Directory.GetFiles (carpetaOrigen);  
            var random = new Random();
            var archivosAleatorios = archivos.OrderBy(x => random.Next()).Take(25).ToArray();

            foreach(var archivo in archivosAleatorios)
            {
                string nombreArchivo = Path .GetFileName(archivo);
                string destino = Path.Combine(carpetaDestino, nombreArchivo);
                File.Copy(archivo, destino, overwrite: true);
            }

            Console.WriteLine($"Playlist '{nombrePlaylist}' creada en el escritorio con {archivosAleatorios.Length} archivos ");
        }
    }
}
