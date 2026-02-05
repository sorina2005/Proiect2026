using System.Collections.Generic;

namespace Proiect2026
{
    public static class dateglobale
    {
        // colectie pentru intrebari accesibila peste tot
        public static List<intrebare> listaintrebari = new List<intrebare>();

        // lucrul cu matrice bi-dimensionala (nume jucator si scor)
        public static string[,] matricescoruri = new string[10, 2];
        public static int contorscoruri = 0;

        public static string numejucatorcurent = "anonim";
    }
}