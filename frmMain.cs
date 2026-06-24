using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Resources;
using System.Text;
using System.Windows.Forms;
//Manraj Thind
//June/13/2025

namespace BlackJack
{
    public partial class Form1 : Form
    {
        //global variables
        Deck deck;
        Hand playerHand;
        Hand dealerHand;
        private int playerMoney = 5000;
        private bool roundOver = false;
        private int currentBet = 0;




        public Form1()
        {
            //have everything set in case the game is restarted 
            InitializeComponent();
            btnDeal.Enabled = true;
            btnHold.Enabled = false;
            lblDollarValue.Text = "$" + playerMoney.ToString();

            //make the labels empty so it updates with the score of the player and dealer(need la kept as then I know where they are)
            lblPlayerScore.Text = "";
            lblDealerScore.Text = "";

            //double buffed is used as it draws the graphics in memory before using them
            //without this the cards show up half drawn so google said this was best course of action
            this.DoubleBuffered = true;


        }

        private void fileNew_Click(object sender, EventArgs e)
        {
            deck = new Deck();
            deck.Shuffle();

            //have player and dealer hands separte as it makes randomizing them easier 
            playerHand = null;
            dealerHand = null;

            //cause form to repaint itself
            this.Invalidate();

            //restart round and reset the values of the player and deal
            roundOver = false;
            lblPlayerScore.Text = "";
            lblDealerScore.Text = "";

            //enable the deal button so a new game begins
            btnDeal.Enabled = true;
            btnHold.Enabled = false;
            lblDollarValue.Text = "$" + playerMoney.ToString();



        }

        private void fileExit_Click(object sender, EventArgs e)
        {
            Application.Exit(); //end application          

        }

        private void btnDeal_Click(object sender, EventArgs e)
        {
            //if statement to check if round is over
            if (roundOver)
            {
                MessageBox.Show("Start a new round.");
                return;
            }

            //if statement to see if player has enough money
            if (playerMoney < 2)
            {
                MessageBox.Show("You're out of money! Game over.");
                btnDeal.Enabled = false;
                btnHold.Enabled = false;
                return;
            }

            //uses a tryparse with or to check if the player has enough money with out assigning the number value to the currentBet variable
            if (!int.TryParse(txtBet.Text, out currentBet) || currentBet < 2 || currentBet > 500)
            {
                MessageBox.Show("Please enter a valid bet between $2 and $500.");
                return;
            }

            //check to see which is greater
            if (currentBet > playerMoney)
            {
                MessageBox.Show("You do not have enough money to make this bet.");
                return;
            }

            //if deck null reshuffle it
            if (deck == null)
            {
                deck = new Deck();
                deck.Shuffle();
            }

            //give the player and dealer 2 cards to the player can decide what is it and deal or hold
            if (playerHand == null && dealerHand == null)
            {
                playerHand = new Hand();
                dealerHand = new Hand();
                playerHand.AddCard(deck.Deal());
                dealerHand.AddCard(deck.Deal());
                playerHand.AddCard(deck.Deal());
                dealerHand.AddCard(deck.Deal());
            }
            else
            {
                playerHand.AddCard(deck.Deal());
            }

            //update the score of the player and dealer
            int score = playerHand.getScore();
            lblPlayerScore.Text = "Player: " + score;
            lblDealerScore.Text = "Dealer: ?";

            //if the score is 21 call blackjack and have the round be over
            if (score == 21)
            {
                MessageBox.Show("Blackjack!");
                //multiply the current bid by 1.5 
                playerMoney += (int)(1.5 * currentBet);
                lblDollarValue.Text = "$" + playerMoney.ToString();

                //restart round and disable hold and deal
                roundOver = true;
                btnDeal.Enabled = false;
                btnHold.Enabled = false;
            }
            //else if statement showing if they go above 21 which is bust which takes money and resets round
            else if (score > 21)
            {
                MessageBox.Show("Bust! You went over 21.");
                playerMoney -= currentBet;
                lblDollarValue.Text = "$" + playerMoney.ToString();

                //restart round and disable hold and deal
                roundOver = true;
                btnDeal.Enabled = false;
                btnHold.Enabled = false;
            }

            //cause form to repaint itself and restart the cards
            this.Invalidate();
            btnHold.Enabled = true;

        }

        private void btnHold_Click(object sender, EventArgs e)
        {
            //keep giving the dealer cards until score 17 as per blackjack rules they must hit or stand at 17
            //while statement so it always happens and call it to add it
            while (dealerHand.getScore() < 17)
            {
                dealerHand.AddCard(deck.Deal());
            }

            //use the numbers via int and getScore() to add them up and see what they outcome is and string variable to keep track
            int pScore = playerHand.getScore();
            int dScore = dealerHand.getScore();
            string result;

            //update the scores for player and dealer
            lblDealerScore.Text = "Dealer: " + dScore;
            lblPlayerScore.Text = "Player: " + pScore;

            //series of if and else if statements checking the different outcomes and updating the player's money
            //if the dealer has 21 have them win
            if (dScore == 21)
            {
                result = "Dealer has Blackjack!";
                playerMoney -= currentBet;
            }

            //if they bust have the player win
            else if (dScore > 21)
            {
                result = "Dealer busted. You win!";
                playerMoney += currentBet;
            }

            //if the player has a greater number than the dealer pre 21 they win
            else if (pScore > dScore)
            {
                result = "You win!";
                playerMoney += currentBet;
            }

            //if the dealer does they win
            else if (pScore < dScore)
            {
                result = "Dealer wins.";
                playerMoney -= currentBet;
            }

            //if they have the same number it's a tie
            else
            {
                result = "It's a tie.";
            }

            //update the label and show the player via messagebox the outcome
            lblDollarValue.Text = "$" + playerMoney.ToString();
            MessageBox.Show(result);

            //if statement to see if they have enough money
            if (playerMoney < 2)
            {
                MessageBox.Show("You're out of money! Game over.");
                btnDeal.Enabled = false;
                btnHold.Enabled = false;
                return;
            }

            //round over and causes them to retry
            roundOver = true;
            btnDeal.Enabled = true;
            btnHold.Enabled = false;

            //cause form to repaint itself
            this.Invalidate();

        }




        //override OnPaint event
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            //draw Hand for player
            if (playerHand != null)
            {
                playerHand.DrawHand(e.Graphics, 250);
            }

            //draw Hand for Dealer
            if (dealerHand != null)
            {
                dealerHand.DrawHand(e.Graphics, 50);
            }


        }

    }

}

