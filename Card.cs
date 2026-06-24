using System;
using System.Drawing;
using System.Drawing.Drawing2D;
//Header comments

namespace BlackJack
{
    class Card
    {

        ////*************************************************************
        ////Fields
        ////*************************************************************
        private int mValue; //face value of the card 2-11
        private string mCardName; //card name (in resource file) for the card to draw it


        ////*************************************************************
        ////Constructors
        ////*************************************************************
        public Card(int value, string name)
        {
            mValue = value;
            mCardName = name;
        }

        ////*************************************************************
        ////Properties (accessor and mutators)
        ////*************************************************************
        ////create a property to get access to the card value
        public int Value
        {
            get { return mValue; }
        }

        public string CardName
        {
            get { return mCardName; }
        }

        public void DrawCard(Graphics g, int x, int y)
        {
            //this draws the card on the surface g at
            //the location x and y 
            //use Bitmap to access it in the resourcemanager and assign the cardname value to it
            Bitmap cardImg = (Bitmap)Resource1.ResourceManager.GetObject(mCardName);
            if (cardImg != null)
            {
                g.DrawImage(cardImg, x, y, 70, 100);
            }
        }

    }

}
