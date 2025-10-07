using System;

public enum StatoCivile
{
    Sposato,
    NonSposato
}

public class NomeAmico
{

    public string Nome { get; set; }
    public string Cognome { get; set; }
    public string Indirizzo { get; set; }
    public string Email { get; set; }
    public string Telefono { get; set; }

    public StatoCivile StatoCivile { get; set; } 

    public NomeAmico()
    {
        Nome = "N/D";
        Cognome = "N/D";
        Indirizzo = "N/D";
        Email = "N/D";
        Telefono = "N/D";
        StatoCivile = StatoCivile.NonSposato; 
    }
    public NomeAmico(string nome, string cognome, string indirizzo, string email, string telefono, StatoCivile statoCivile)
    {
        Nome = nome;
        Cognome = cognome;
        Indirizzo = indirizzo;
        Email = email;
        Telefono = telefono;
        StatoCivile = statoCivile;
    }
    public override string ToString()
    {
        return $"Nome: {Nome}\nCognome: {Cognome}\nIndirizzo: {Indirizzo}\nEmail: {Email}\nTelefono: {Telefono}\nStatoCivile: {StatoCivile}";
    }

    public static NomeAmico Parse(string testo)
    {
        string[] righe = testo.Split('\n');

        string nome = righe[0].Replace("Nome: ", "").Trim();
        string cognome = righe[1].Replace("Cognome: ", "").Trim();
        string indirizzo = righe[2].Replace("Indirizzo: ", "").Trim();
        string email = righe[3].Replace("Email: ", "").Trim();
        string telefono = righe[4].Replace("Telefono: ", "").Trim();
        string statoCivileString = righe[5].Replace("StatoCivile: ", "").Trim();

        StatoCivile statoCivile = (StatoCivile)Enum.Parse(typeof(StatoCivile), statoCivileString);

        return new NomeAmico(nome, cognome, indirizzo, email, telefono, statoCivile);
    }
}
