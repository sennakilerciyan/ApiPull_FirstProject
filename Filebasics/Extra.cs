using System;
using System.Collections.Generic;
using System.Text;
using static System.Console;

namespace Filebasics
{
    internal class Extra
    {
        /*static void Main(string[] args)
        {
            try
            {
                WriteLine("Hoe oud ben je?");
                int x = int.Parse(ReadLine());

                if (x >= 18)
                {
                    WriteLine("Je mag naar binnen");
                }

                else
                {
                    WriteLine("Je bent te jong");
                }

            }

            catch (FormatException ex)
            {
                WriteLine("Alleen getallen gelden als een geldige input.");

                string logging = $"{DateTime.Now}: {ex.Message}{Environment.NewLine}";

                File.AppendAllText("C:\\C#\\ApiOefenen\\LocalFiles\\Log.txt", logging);*/


    }
            //File.WriteAllText("C:\\C#\\ApiOefenen\\LocalFiles\\Voorstellen.txt", "Hallo, ik ben Senna.");
            // file aangemaakt en tekst eraan toegevoegd. als de file al bestond dan wordt het overschreven.

            //File.AppendAllText("C:\\C#\\ApiOefenen\\LocalFiles\\Voorstellen.txt", "En ik ben 19 jaar oud!");
            // hiermee heb ik tekst toegevoegd zonder het te overschrijven.

            //string inhoud = File.ReadAllText("C:\\C#\\ApiOefenen\\LocalFiles\\Voorstellen.txt");
            //WriteLine(inhoud);
            // hiermee print ik het op het scherm.
}
    

