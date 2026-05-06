namespace Mitgliederverwaltung.Models
{
    public class Mitglied
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Nachname { get; set; }
        public string Spitzname { get; set; }
        public int Alter {  get; set; }
        public bool hatBezahlt { get; set; }
    }
}
