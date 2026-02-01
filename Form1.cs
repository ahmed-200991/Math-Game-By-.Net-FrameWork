using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Math_Game
{
    public partial class Form1 : Form
    {
        enum enQuestionLevel { Easy = 1, Med = 2, Hard = 3, Mix = 4 };
        enum enOpType { Add = 1, Sub = 2, Mul = 3, Div = 4, MixOp = 5 };

        class stQuestion
        {
            public int Num1;
            public int Num2;
            public enOpType OpType;
            public enQuestionLevel QuestionLevel;
            public int PlayerAnswer;
            public int CorrectAnswer;
            public bool AnswerResult;
        };

        class stQuizz
        {
            public stQuestion[] QuestionsList;
            public short NumOfQuestions;
            public enOpType OpType;
            public enQuestionLevel QuestionLevel;
            public short NumOfRightAnswer;
            public short NumOfWrongAnswer;
            public bool IsPass;
        };

        int SimpleCalculator(int Number1, int Number2, enOpType OpType)
        {
            switch (OpType)
            {
                case enOpType.Add:
                    return Number1 + Number2;
                case enOpType.Sub:
                    return Number1 - Number2;
                case enOpType.Mul:
                    return Number1 * Number2;
                case enOpType.Div:
                    return Number1 / Number2;
                default:
                    return Number1 + Number2;
            }
        }
        Random rnd = new Random();
        stQuizz Quiz;
        int CurrentQuestion = 0;
        enOpType GetRandomOpType()
        {
            int Op = rnd.Next(1, 5);
            return (enOpType)Op;
        }
        stQuestion GenerateQuestion(enQuestionLevel QuestionLevel, enOpType OpType)
        {
            stQuestion Question = new stQuestion();
            if (QuestionLevel == enQuestionLevel.Mix)
            {
                QuestionLevel = (enQuestionLevel)rnd.Next(1, 4);
            }

            if (OpType == enOpType.MixOp)
            {
                OpType = GetRandomOpType();
            }

            Question.OpType = OpType;

            switch (QuestionLevel)
            {
                case enQuestionLevel.Easy:
                    Question.Num1 = rnd.Next(1, 10);
                    Question.Num2 = rnd.Next(1, 10);

                    Question.CorrectAnswer = SimpleCalculator(Question.Num1, Question.Num2, Question.OpType);
                    Question.QuestionLevel = QuestionLevel;
                    return Question;
                case enQuestionLevel.Med:
                    Question.Num1 = rnd.Next(10, 50);
                    Question.Num2 = rnd.Next(10, 50);

                    Question.CorrectAnswer = SimpleCalculator(Question.Num1, Question.Num2, Question.OpType);
                    Question.QuestionLevel = QuestionLevel;
                    return Question;
                case enQuestionLevel.Hard:
                    Question.Num1 = rnd.Next(50, 100);
                    Question.Num2 = rnd.Next(50, 100);

                    Question.CorrectAnswer = SimpleCalculator(Question.Num1, Question.Num2, Question.OpType);
                    Question.QuestionLevel = QuestionLevel;
                    return Question;
            }
            return Question;
        }

        string GetSymboleOpType(enOpType OpType)
        {
            switch (OpType)
            {
                case enOpType.Add:
                    return "+";
                case enOpType.Sub:
                    return "-";
                case enOpType.Div:
                    return "/";
                case enOpType.Mul:
                    return "*";
                default:
                    return "Mix";
            }
        }
        void PrintQuestion()
        {
            stQuestion Ques = Quiz.QuestionsList[CurrentQuestion];

            lblQuestionNum.Text = "Question [ " + (CurrentQuestion + 1) + " / " + Quiz.NumOfQuestions + " ]";
            lblNum1.Text = (Ques.Num1).ToString();
            lblNum2.Text = (Ques.Num2).ToString();
            lblOp.Text = GetSymboleOpType(Ques.OpType);
            txtReadAnswer.Clear();
            txtReadAnswer.Focus();
            
        }
        void CorrectCurrentQuestion()
        {
            if (!int.TryParse(txtReadAnswer.Text, out int answer))
            {
                MessageBox.Show("Enter a Valid Number", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            stQuestion Ques = Quiz.QuestionsList[CurrentQuestion];
            Ques.PlayerAnswer = answer;
            if (Ques.PlayerAnswer != Ques.CorrectAnswer)
            {
                Ques.AnswerResult = false;
                Quiz.NumOfWrongAnswer++;
                lblRightOrWrong.ForeColor = Color.Red;
                MessageBox.Show("Wrong Answer :-(\nThe Right Answer Is " + Ques.CorrectAnswer, "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblRightOrWrong.Text = "Wrong";
            }
            else
            {
                Ques.AnswerResult = true;
                Quiz.NumOfRightAnswer++;
                lblRightOrWrong.Text = "Right";
                lblRightOrWrong.ForeColor = Color.LightGreen;
            }
        }
        string GetFinalResult(bool Result)
        {
            if (Result)
                return "PASS :-)";
            else
                return "FAIL :-(";
        }
        void PrintQuizResults()
        {
            Quiz.IsPass = (Quiz.NumOfRightAnswer >= Quiz.NumOfWrongAnswer);
            MessageBox.Show("--------------------------------------------\n"
                + "           Final Result Is: " + GetFinalResult(Quiz.IsPass) +
                "\n--------------------------------------------" +
                "\nNumber Of Questions     : " + Quiz.NumOfQuestions +
                "\nQuestions Level         : " + cbLevel.Text +
                "\nOperation Type          : " + cbOp.Text +
                "\nNumber Of Right Answers : " + Quiz.NumOfRightAnswer +
                "\nNumber Of Wrong Answers : " + Quiz.NumOfWrongAnswer +
                "\n--------------------------------------------\n", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        byte GetNumLeverl(ComboBox comboBox)
        {
            if (comboBox.Text == "Easy")
                return 1;
            else if(comboBox.Text == "Medium")
                return 2;
            else if(comboBox.Text == "Hard")
                return 3;
            else
                return 4;
        }
        byte GetNumOp (ComboBox comboBox)
        {
            if(comboBox.Text == "Add +")
                return 1;
            else if(comboBox.Text == "Sub  -")
                return 2;
            else if(comboBox.Text == "Mul  x")
                return 3;
            else if(comboBox.Text == "Div   /")
                return 4;
            else
                return 5;
        }
        void PlayMathGame()
        {
            Quiz = new stQuizz();
            Quiz.NumOfQuestions = Convert.ToInt16(txtNumOfQuestions.Text);
            
            Quiz.QuestionsList = new stQuestion[Quiz.NumOfQuestions];
            
            Quiz.QuestionLevel = (enQuestionLevel)GetNumLeverl(cbLevel);
            Quiz.OpType = (enOpType)GetNumOp(cbOp);

            for (int i = 0; i< Quiz.NumOfQuestions; i++)
            {
                Quiz.QuestionsList[i] = GenerateQuestion(Quiz.QuestionLevel, Quiz.OpType);
            }
            Quiz.NumOfRightAnswer = 0;
            Quiz.NumOfWrongAnswer = 0;
            CurrentQuestion = 0;
            PrintQuestion();
        }
        void ResetScreen()
        {
            label2.Enabled = true;
            txtNumOfQuestions.Enabled = true;
            cbLevel.Enabled = true;
            cbOp.Enabled = true;
            btnStartGame.Enabled = true;
            btnNext.Text = "Next";

            lblQuestionNum.Enabled = false;
            lblNum1.Enabled = false;
            lblNum2.Enabled = false;
            lblOp.Enabled = false;
            lblRightOrWrong.Enabled = false;
            lblQuestionNum.Enabled = false;
            txtReadAnswer.Enabled = false;
            label7.Enabled = false;
            btnNext.Enabled = false;

            CurrentQuestion = 0;
            txtNumOfQuestions.Text = "2";
            cbLevel.Text = "Level";
            cbOp.Text = "Operation";

        }
        
        public Form1()
        {
            InitializeComponent();
            this.Height = 650;
            this.Width = 900;
        }

        //  EVENTS >>>
        private void button1_MouseHover(object sender, EventArgs e)
        {
            btnStartGame.BackColor = Color.Red;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            btnStartGame.BackColor = Color.LightGreen;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            while (!int.TryParse(txtNumOfQuestions.Text, out int Number) || txtNumOfQuestions.Text == "0")
            {
                MessageBox.Show("Enter a Valid Number", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtReadAnswer.Clear();
                txtReadAnswer.Focus();
                return;
            }

            if (cbOp.Text == "Operation")
            {
                cbOp.Text = "Add +";
            }
            if (cbLevel.Text == "Level")
            {
                cbLevel.Text = "Easy";
            }

            lblNum1.ForeColor = Color.White;
            lblNum2.ForeColor = Color.White;
            lblOp.ForeColor = Color.White;
            lblQuestionNum.ForeColor = Color.White;
            txtReadAnswer.ForeColor = Color.Black;
            txtReadAnswer.Enabled = true;
            txtReadAnswer.BackColor = Color.WhiteSmoke;
            label7.ForeColor = Color.White;
            btnNext.ForeColor = Color.White;
            btnNext.BackColor = Color.MediumSeaGreen;

            lblQuestionNum.Enabled = true;
            lblNum1.Enabled = true;
            lblNum2.Enabled = true;
            lblOp.Enabled = true;
            lblRightOrWrong.Enabled = true;
            lblQuestionNum.Enabled = true;
            txtReadAnswer.Enabled = true;
            label7.Enabled = true;
            btnNext.Enabled = true;
            lblRightOrWrong.Text = "";

            btnStartGame.Enabled = false;
            cbOp.Enabled = false;
            cbLevel.Enabled = false;
            txtNumOfQuestions.Enabled = false;
            label2.Enabled = false;

            
            PlayMathGame();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtReadAnswer.Text, out int answer))
            {
                MessageBox.Show("Enter a Valid Number", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtReadAnswer.Clear();
                txtReadAnswer.Focus();
                return;
            }
            lblRightOrWrong.ForeColor = Color.Black;

            CorrectCurrentQuestion();
            CurrentQuestion++;

            if (CurrentQuestion < Quiz.NumOfQuestions)
                PrintQuestion();
            else
                PrintQuizResults();

            if(CurrentQuestion == Quiz.NumOfQuestions)
            {
                if (MessageBox.Show("Play Again?", "Again", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    ResetScreen();
                }
                else
                {
                    Close();
                }

            }
        }
    }
}