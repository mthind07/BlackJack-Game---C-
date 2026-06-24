using System;
using System.Drawing;
using System.Drawing.Drawing2D;
//Header Comments

namespace BlackJack
{
    class Hand
    {

        ////*************************************************************
        ////Fields
        ////*************************************************************
        private Card[] mHand;
        private int mCards;

        ////*************************************************************
        ////Constructor
        ////*************************************************************
        public Hand()
        {
            mHand = new Card[52];
            mCards = 0;
        }

        ////*************************************************************
        ////Methods
        ////*************************************************************
        public void AddCard(Card card)
        {
            mHand[mCards] = card;
            mCards++;
        }

        public int getScore()
        {
            //loop through each card and 
            //add up the value of the card

            //variables for score and acecount
            int score = 0;
            int aceCount = 0;

            //for statement to check value
            for (int i = 0; i < mCards; i++)
            {
                score += mHand[i].Value;
                if (mHand[i].Value == 11)
                {
                    aceCount++;
                }
            }

            //while statement to subract
            while (score > 21 && aceCount > 0)
            {
                score = score - 10;
                aceCount--;
            }

            return score;
        }

        ////*************************************************************
        ////Properties
        ////*************************************************************
        public Card GetCard(int index)
        {
            return mHand[index];
        }

        public int CardCount()
        {
            return mCards;
        }


        public void DrawHand(Graphics g, int y)
        {
            //loop through each card in the hand
            //and calculate the x and y position
            //and call Draw Card
            for (int i = 0; i < mCards; i++)
            {
                if (mHand[i] != null)
                {
                    mHand[i].DrawCard(g, 10 + i * 80, y);
                }
                
            }
        }



    }
}
