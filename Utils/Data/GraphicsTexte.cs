using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApprentissage.Utils.Data
{
    public static class GraphicsTexte
    {
        public static string GraphicTexte1 =
            //  5"NT/Texte, X;  Y; Size; TXT;       Coul Resistance
            "NT,    0; -2; 17;  1 ; 0," +
            //  8"RS/RecSelection, X, Y, Width, Height, rayon, Epais, Coul, fond   
            "RS,           0; 4; 29;    13;     1;      0;      0;    11, " +
            //  5"PA/Pastille, X,   Y,   Rayon, Epais, Coul, Fond
            "PA,      6.5;10.5;  2;      1;      0;     12, " +
            //  5"LH/LineHorizo, X,  Y,     Long,   Epais, Coul
            "LH,         8;  10.5;  12.5;     1;      0, " +
            //  8"RE/RECT, X,    Y,  Width, Height, Rayon, Epais, Coul, fond  
            "RE,  11;   8.5; 7;     4;      0.1;   1;     0;      0," +
            //  5"PA/Pastille, X,   Y,      Rayon, Epais, Coul, Fond
            "PA,      22.5; 10.5;   2;     1;     0;    12," +
            //  5"NT/Texte, X;  Y; Size; TXT;       Coul R2       120Ω
            "NT,    0; 16; 17; 2 ; 0," +
            "F";
    public static string GraphicTexte2 =
        //  5"NT/Texte, X;  Y; Size; TXT;          Coul
        "NT,            0; -2; 17;   Condensateur; 0," +
        //  8"RS/RecSelection, X, Y, Width, Height, rayon, Epais, Coul, fond   
        "RS,                   0; 4; 31;    13;     1;      1;      0;   11, " +
        //  5"PA/Pastille, X,   Y,   Rayon, Epais, Coul, Fond
        "PA,             6.5; 10.5;  2;      1;      0;     12, " +
        //  5"LH/LineHorizo, X,  Y,     Long,   Epais, Coul
        "LH,                 8;  10.5;  16;   1  ;      0, " +
        //  8"RE/RECT, X,    Y,  Width, Height, Rayon, Epais, Coul, fond  
        "RE,          12;  8.5;  7;     4;      0.1;   1;     0;      0," +
        //  5"PA/Pastille, X,   Y,      Rayon, Epais, Coul, Fond
        "PA,            22.5; 10.5;     2;     1;     0;    12," +
        //  5"NT/Texte, X;  Y; Size; TXT;          Coul
        "NT,            0; 16; 17;     R2    120H; 0," +
        "F";

    public static string GraphicTexte3 =
        //  5"NT/Texte, X;  Y; Size; TXT;          Coul
        "NT,            0; -2; 17;   Diode; 0," +
        //  8"RS/RecSelection, X, Y, Width, Height, rayon, Epais, Coul, fond   
        "RS,                   0; 4; 31;    13;     1;      0;      0;    11, " +
        //  5"PA/Pastille, X,   Y,   Rayon, Epais, Coul, Fond
        "PA,             6.5; 10.5;  2;      1;      0;     12, " +
        //  5"LH/LineHorizo, X,  Y,     Long,   Epais, Coul
        "LH,                 8;  10.5;  16;     1;      0, " +
        //  8"RE/RECT, X,    Y,  Width, Height, Rayon, Epais, Coul, fond  
        "RE,          12;  8.5;  7;     4;      0.1;   1;     0;      0," +
        //  5"PA/Pastille, X,   Y,      Rayon, Epais, Coul, Fond
        "PA,            22.5; 10.5;     2;     1;     0;    12," +
        //  5"NT/Texte, X;  Y; Size; TXT;          Coul
        "NT,            0; 16; 17;   D3     1N4148;     0," +
        //  5"PA/Pastille, X,   Y,   Rayon, Epais, Coul, Fond
        "PA,              28;  20;     1.5;     1;     0;    12," +

        "F";

    public static string GraphicTexte4 =
        //  5"NT/Texte, X;  Y; Size; TXT;          Coul
        "NT,            0; -2; 17;   Condensateur; 0," +
        //  8"RS/RecSelection, X, Y, Width, Height, rayon, Epais, Coul, fond   
        "RS,                   0; 4; 31;    13;     1;      0;      0;    11, " +
        //  5"PA/Pastille, X,   Y,   Rayon, Epais, Coul, Fond
        "PA,             6.5; 10.5;  2;      1;      0;    12, " +
        //  5"LH/LineHorizo, X,  Y,     Long,   Epais, Coul
        "LH,                 8;  10.5;  16;     1;      0, " +
        //  8"RE/RECT, X,    Y,  Width, Height, Rayon, Epais, Coul, fond  
        "RE,          12;  8.5;  1;     6;      0.1;   1;     0;      0," +
        "RE,          16;  8.5;  1;     6;      0.1;   1;     0;      0," +
        //  5"LH/LineHorizo, X,  Y,     Long,   Epais, Coul
        "LH,                 8;  10.5;  16;     1;      0, " +
        //  5"PA/Pastille, X,   Y,      Rayon, Epais, Coul, Fond
        "PA,            22.5; 10.5;     2;     1;     0;    12," +
        //  5"NT/Texte, X;  Y; Size; TXT;          Coul
        "NT,            0; 16; 17;     C2         10µF; 0," +
        "F";
    public static string GraphicTexte5 =
        //  5"NT/Texte, X;  Y; Size; TXT;          Coul
        "NT,            0; -5; 17;  CI 555; 0," +
        //  8"RS/RecSelection, X, Y, Width, Height, rayon, Epais, Coul, fond   
        "RS,                   0; 0; 37;    29;     1;      1;      0;    11, " +
        //  5"PA/Pastille, X,   Y,   Rayon, Epais, Coul, Fond
        "PA,             6.5;   6.5;  2;      1;      0 ;    12, " +
        "PA,             14.5;  6.5;  2;      1;      0;     12, " +
        "PA,             22.5;  6.5;  2;      1;      0;     12, " +
        "PA,             30.5;  6.5;  2;      1;      0;     12, " +

        "PA,             6.5;   22.5;  2;      1;      0;     12, " +
        "PA,             14.5;  22.5;  2;      1;      0;     12, " +
        "PA,             22.5;  22.5;  2;      1;      0;     12, " +
        "PA,             30.5;  22.5;  2;      1;      0;     12, " +
        "NT,              5.5; 8.5; 15;1     2     3     4; 0," +
        "NT,              5.5; 15;15;  5     6     7     8; 0," +
        "LH,            33;28;3;1;2," +
        "LV,            36;28.5;-3;1;2," +

        "F";
}
}
