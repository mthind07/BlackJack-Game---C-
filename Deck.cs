using System;
using System.Drawing;
using System.Drawing.Drawing2D;
//Header Comments

namespace BlackJack
{
    class Deck
    {

        ////*************************************************************
        ////Fields
        ////*************************************************************
        private Card[] mDeck;
        private int mNextCard;


        ////*************************************************************
        ////Constructors
        ////*************************************************************
        public Deck()
        {
            //create all 52 cards and assign them to the deck variable
            mDeck = new Card[52];
            mNextCard = 0;

            //create the 52 cards and assign to deck
            //do a loop to simplify them
            for (int i = 0; i < 52; i++)
            {
                int faceValue = (i % 13) + 1;

                if (faceValue > 10)
                {
                    faceValue = 10;
                }

                if (faceValue == 1)
                {
                    faceValue = 11;
                }

                mDeck[i] = new Card(faceValue, "Card" + (i + 1));
            }
        }

        ////*************************************************************
        ////Methods
        ////*************************************************************
        public void Shuffle()
        {
            //This shuffles the deck
            //use the Random class to generate the shuffling
            Random rand = new Random();
            //for loop to simplify 
            for (int i = 0; i < mDeck.Length; i++)
            {
                int j = rand.Next(mDeck.Length);
                Card temp = mDeck[i];
                mDeck[i] = mDeck[j];
                mDeck[j] = temp;
            }
            mNextCard = 0;
        }

        ////*************************************************************
        ////Properties
        ////*************************************************************
        public Card Deal()
        {
            //if statement works better as it can return null if anything happens
            if (mNextCard < mDeck.Length)
            {
                Card cardd = mDeck[mNextCard];
                mNextCard++;
                return cardd;
            }
            return null;

        }




    }
}
