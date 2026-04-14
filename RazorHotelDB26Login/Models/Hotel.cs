namespace RazorHotelDB26Login.Models
{
    public class Hotel
    {
        public int HotelNr { get; set; }
        public String Navn { get; set; } //Denne property omhandler information hotellets navn
        public String Adresse { get; set; }

        public Hotel()
        {
        }

        /// <summary>
        /// Dette er en konstruktor til at skabe et hotel
        /// </summary>
        /// <param name="hotelNr">Identificerer unikt et hotel</param>
        /// <param name="navn">navnet på hotellet</param>
        /// <param name="adresse">hotellets adress</param>
        public Hotel(int hotelNr, string navn, string adresse)
        {
            HotelNr = hotelNr;
            Navn = navn;
            Adresse = adresse;
        }

        public override string ToString()
        {
            return $"{nameof(HotelNr)}: {HotelNr}, {nameof(Navn)}: {Navn}, {nameof(Adresse)}: {Adresse}";
        }
    }
}
