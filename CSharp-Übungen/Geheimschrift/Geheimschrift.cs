using System.Collections.Generic;

namespace Lösungsschlüssel
{
    class Geheimschrift
    {
        public char BestimmtesZeichen { get; private set; }
        public char VerschlüsseltesZeichen { get; private set; }

        public Geheimschrift(char bestimmtesZeichen, char verschlüsseltesZeichen)
        {
            BestimmtesZeichen = bestimmtesZeichen;
            VerschlüsseltesZeichen = verschlüsseltesZeichen;
        }
    }

    class AuflistungDerZugewiesenenZeichen
    {
        public List<Geheimschrift> zugewiesendeZeichen = new List<Geheimschrift>();

        public AuflistungDerZugewiesenenZeichen()
        {
            zugewiesendeZeichen = new List<Geheimschrift>();
            InitialisiereZugewiesendeZeichen();
        }

        private void InitialisiereZugewiesendeZeichen()
        {
            zugewiesendeZeichen.Add(new Geheimschrift('A', 'o'));
            zugewiesendeZeichen.Add(new Geheimschrift('a', 'u'));
            zugewiesendeZeichen.Add(new Geheimschrift('B', 'K'));
            zugewiesendeZeichen.Add(new Geheimschrift('b', '0'));
            zugewiesendeZeichen.Add(new Geheimschrift('C', '6'));
            zugewiesendeZeichen.Add(new Geheimschrift('c', 'Ä'));
            zugewiesendeZeichen.Add(new Geheimschrift('D', '7'));
            zugewiesendeZeichen.Add(new Geheimschrift('d', 'B'));
            zugewiesendeZeichen.Add(new Geheimschrift('E', 'U'));
            zugewiesendeZeichen.Add(new Geheimschrift('e', 'q'));
            zugewiesendeZeichen.Add(new Geheimschrift('F', 'N'));
            zugewiesendeZeichen.Add(new Geheimschrift('f', 'r'));
            zugewiesendeZeichen.Add(new Geheimschrift('G', 'M'));
            zugewiesendeZeichen.Add(new Geheimschrift('g', 'ö'));
            zugewiesendeZeichen.Add(new Geheimschrift('H', 'R'));
            zugewiesendeZeichen.Add(new Geheimschrift('h', 'I'));
            zugewiesendeZeichen.Add(new Geheimschrift('I', 'z'));
            zugewiesendeZeichen.Add(new Geheimschrift('i', '1'));
            zugewiesendeZeichen.Add(new Geheimschrift('J', 'm'));
            zugewiesendeZeichen.Add(new Geheimschrift('j', ','));
            zugewiesendeZeichen.Add(new Geheimschrift('K', 'f'));
            zugewiesendeZeichen.Add(new Geheimschrift('k', 'O'));
            zugewiesendeZeichen.Add(new Geheimschrift('L', 's'));
            zugewiesendeZeichen.Add(new Geheimschrift('l', 'ü'));
            zugewiesendeZeichen.Add(new Geheimschrift('M', '4'));
            zugewiesendeZeichen.Add(new Geheimschrift('m', 'ß'));
            zugewiesendeZeichen.Add(new Geheimschrift('N', 'C'));
            zugewiesendeZeichen.Add(new Geheimschrift('n', 'a'));
            zugewiesendeZeichen.Add(new Geheimschrift('O', 'Z'));
            zugewiesendeZeichen.Add(new Geheimschrift('o', '-'));
            zugewiesendeZeichen.Add(new Geheimschrift('P', 'S'));
            zugewiesendeZeichen.Add(new Geheimschrift('p', 'T'));
            zugewiesendeZeichen.Add(new Geheimschrift('Q', '2'));
            zugewiesendeZeichen.Add(new Geheimschrift('q', 'ä'));
            zugewiesendeZeichen.Add(new Geheimschrift('R', '8'));
            zugewiesendeZeichen.Add(new Geheimschrift('r', '='));
            zugewiesendeZeichen.Add(new Geheimschrift('S', 't'));
            zugewiesendeZeichen.Add(new Geheimschrift('s', 'h'));
            zugewiesendeZeichen.Add(new Geheimschrift('T', 'k'));
            zugewiesendeZeichen.Add(new Geheimschrift('t', 'F'));
            zugewiesendeZeichen.Add(new Geheimschrift('U', 'v'));
            zugewiesendeZeichen.Add(new Geheimschrift('u', 'W'));
            zugewiesendeZeichen.Add(new Geheimschrift('V', 'H'));
            zugewiesendeZeichen.Add(new Geheimschrift('v', 'i'));
            zugewiesendeZeichen.Add(new Geheimschrift('W', 'D'));
            zugewiesendeZeichen.Add(new Geheimschrift('w', '!'));
            zugewiesendeZeichen.Add(new Geheimschrift('X', 'Ö'));
            zugewiesendeZeichen.Add(new Geheimschrift('x', 'Ü'));
            zugewiesendeZeichen.Add(new Geheimschrift('Y', '?'));
            zugewiesendeZeichen.Add(new Geheimschrift('y', 'V'));
            zugewiesendeZeichen.Add(new Geheimschrift('Z', '.'));
            zugewiesendeZeichen.Add(new Geheimschrift('z', 'X'));
            zugewiesendeZeichen.Add(new Geheimschrift('Ä', 'w'));
            zugewiesendeZeichen.Add(new Geheimschrift('ä', 'x'));
            zugewiesendeZeichen.Add(new Geheimschrift('Ö', 'j'));
            zugewiesendeZeichen.Add(new Geheimschrift('ö', 'p'));
            zugewiesendeZeichen.Add(new Geheimschrift('Ü', 'A'));
            zugewiesendeZeichen.Add(new Geheimschrift('ü', 'E'));
            zugewiesendeZeichen.Add(new Geheimschrift('ß', 'l'));
            zugewiesendeZeichen.Add(new Geheimschrift('0', 'd'));
            zugewiesendeZeichen.Add(new Geheimschrift('1', 'Y'));
            zugewiesendeZeichen.Add(new Geheimschrift('2', 'P'));
            zugewiesendeZeichen.Add(new Geheimschrift('3', 'Q'));
            zugewiesendeZeichen.Add(new Geheimschrift('4', 'n'));
            zugewiesendeZeichen.Add(new Geheimschrift('5', 'y'));
            zugewiesendeZeichen.Add(new Geheimschrift('6', 'e'));
            zugewiesendeZeichen.Add(new Geheimschrift('7', 'b'));
            zugewiesendeZeichen.Add(new Geheimschrift('8', 'g'));
            zugewiesendeZeichen.Add(new Geheimschrift('9', 'G'));
            zugewiesendeZeichen.Add(new Geheimschrift('.', '9'));
            zugewiesendeZeichen.Add(new Geheimschrift(',', 'L'));
            zugewiesendeZeichen.Add(new Geheimschrift('-', 'c'));
            zugewiesendeZeichen.Add(new Geheimschrift('!', 'J'));
            zugewiesendeZeichen.Add(new Geheimschrift('?', '3'));
            zugewiesendeZeichen.Add(new Geheimschrift('=', '5'));
            zugewiesendeZeichen.Add(new Geheimschrift(' ', ' '));
        }
    }
}