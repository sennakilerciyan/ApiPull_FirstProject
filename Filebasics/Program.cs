using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using static System.Console;
using static System.Net.WebRequestMethods;

namespace Files
{
    class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                HttpClient client = new HttpClient();
                // class gebruiken om http verzoeken te sturen, en te ontvangen via een url.
                string url = "https://api.open-meteo.com/v1/forecast?latitude=35.65&longitude=139.83&current_weather=true&timezone=Europe/Amsterdam";
                // url in de variabele url zetten om later te gebruiken

                string json = await client.GetStringAsync(url);
                // de json data ophalen. we doen dit async, dat betekend dat het programma doordraait zelfs wanneer de data nog niet is aangekomen.
                // await zorgt er daadwerkelijk voor dat het systeem niet hoeft te freezen terwijl het op de data wacht.

                var option = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                // serializer configureren. we zorgen ervoor dat er niet streng wordt gekeken naar hoofdletters.
                // omdat properties met een hoofdletter moeten beginnen.
                WeerBericht w = JsonSerializer.Deserialize<WeerBericht>(json, option);
                // de json deserializeren. wordt automatich omgezet naar objecten in de classes die we hebben gemaakt.
                // classes speciaal ontworpen voor de data die we extern binnenkrijgen.
                // + de configuratie.

                if (w != null && w.Current_weather != null)
                {
                    WriteLine(w.Latitude);
                    WriteLine(w.Longitude);
                    WriteLine(w.Current_weather.Time);
                    WriteLine(w.Current_weather.Temperature);
                    WriteLine(w.Current_weather.Windspeed);
                    // als de data niet null is dan mag het geprint worden.
                }
            }
            catch(HttpRequestException ex)
            {
                WriteLine("Sorry, er is een fout in het systeem opgetreden.");
                // wanneer de: HttpRequestException optreed, vangt de catch hem op.
                // dit gebeurd bij een slechte- of geen internetconnectie of wanneer er problemen met de server zijn.
            }
            

            /* File.WriteAllText("C:\\C#\\ApiOefenen\\LocalFiles\\persoon.json", """{"naam": "Senna", "leeftijd": 19}""");

              string inhoud = File.ReadAllText("C:\\C#\\ApiOefenen\\LocalFiles\\persoon.json");

              WriteLine(inhoud);
              var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
              Persoon p = JsonSerializer.Deserialize<Persoon>(inhoud, options);

              if (p != null)
              {
                  WriteLine(p.Naam);
                  WriteLine(p.Leeftijd);
              }*/
        }
    }


    class WeerBericht
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public CurrentWeather Current_weather { get; set; }

    }


    class CurrentWeather
    {
        public string Time { get; set; }
        public double Temperature { get; set; }
        public double Windspeed { get; set; }

    }


   
}
