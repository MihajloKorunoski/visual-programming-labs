using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Бесилка
{
    public class Hangman
    {
        public string Word { get; set; }
        public HashSet<char> LettersInWord { get; set; }
        public HashSet<char> GuessedLetters { get; set; }
        public int WrongCount { get; set; }
        public static readonly int MAX_TRIES = 5;

        public Hangman(string word)
        {
            Word = word;
            LettersInWord = new HashSet<char>();
            foreach (char c in Word)
            {
                LettersInWord.Add(Char.ToLower(c));
            }

            GuessedLetters = new HashSet<char>();
            WrongCount = 0;
        }

        public string GetMaskedWord()
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (char c in Word)
            {
                if (LettersInWord.Contains(char.ToLower(c)))
                {
                    stringBuilder.Append("_");
                }
                else
                {
                    stringBuilder.Append(c);
                }

                stringBuilder.Append(" ");
            }

            return stringBuilder.ToString();
        }
        

        public string GetMaskedGuessedLetters()
        {

            StringBuilder stringBuilder = new StringBuilder();
            for (char c = 'a'; c <= 'z'; ++c)
            {
                if (GuessedLetters.Contains(c))
                {
                    stringBuilder.Append(char.ToUpper(c));
                }
                else
                {
                    stringBuilder.Append("_");
                }

                stringBuilder.Append(" ");
            }

            return stringBuilder.ToString();
        }

        public bool GuessLetter(char letter)
        {
            letter = Char.ToLower(letter);
            if (GuessedLetters.Contains(letter))
            {
                return false;
            }
            else
            {
                if (LettersInWord.Contains(letter))
                {
                    LettersInWord.Remove(letter);
                }
                else
                {
                    WrongCount++;
                }
                GuessedLetters.Add(letter);
                return true;
            }
        }

        public bool Win()
        {
            return LettersInWord.Count == 0;
        }

        public bool Lost()
        {
            return WrongCount == MAX_TRIES;
        }
    }
}
