using System;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

public class Card 
{
    public enum Color
    {
        Red,
        Yellow,
        Green, 
        Blue,
        Wild
    } 

    public enum Value
    {
        Zero,
        One,
        Two,
        Three,
        Four,
        Five,
        Six,
        Seven,
        Eight,
        Nine
    }

    public enum Type
    {
        Number,
        Skip,
        Reverse,
        DrawTwo,
        Wild,
        WildDrawFour
    }

    public Card(Color color, Value value, Type type)
    {
        Color = color;
        Value = value;
        Type = type;
    }

    public CanBeStackedOn(Card otherCard)
    {
        return Color == otherCard.Color || Value == otherCard.Value || Type == otherCard.Type || Color == Color.Wild;
    }

    public bool CheckWildCard(Card otherCard)
    {
        return Color == Color.Wild && (otherCard.Color == Color.Red || otherCard.Color == Color.Yellow || otherCard.Color == Color.Green || otherCard.Color == Color.Blue);
    }
}

class MainGame
{
    private static readonly Random _rng = new Random();

    public static void Amesteca(List<Card> pack)
    {
        pack = pack.OrderBy(_ => _rng.Next()).ToList();
    }

    static void Main(string[] args)
    {
        /*
        public event Action<Jucator, Carte>? CarteJucata;
        public event Action<Jucator, int>? CartiPenalizareTrase;
        public event Action<Jucator>? UnoStrigat;
        public event Action<Jucator, int>? RundaCastigata;

        public void JoacaCarte(Jucator jucator, Carte carte)
        {
            CarteJucata?.Invoke(jucator, carte);

            if (jucator.Carti.Count == 1)
                UnoStrigat?.Invoke(jucator);
        }
        */
    }
}