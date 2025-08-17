using Creador_Playlist;


var playlistService = new CrearPlaylistService();

Console.WriteLine("Ingrese el nombre de la playlist:");
string nombrePlaylist = Console.ReadLine();

Console.WriteLine("Ingrese la ruta de la carpeta con las canciones:");
string carpetaOrigen = Console.ReadLine();

//Modelo piloto
//playlistService.CrearPlaylistDesdeCarpeta(nombrePlaylist, carpetaOrigen); 

playlistService.CrearPlaylist(nombrePlaylist, carpetaOrigen);
