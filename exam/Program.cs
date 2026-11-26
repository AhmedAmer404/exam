
using System;

#region Answer

class Answer : ICloneable, IComparable<Answer>
{
    public int AnswerId { get; set; }
    public string AnswerText { get; set; }

    public Answer(int answerId, string answerText)
    {
        AnswerId = answerId;
        AnswerText = answerText;
    }

    public override string ToString()
    {
        return $"{AnswerId}. {AnswerText}";
    }

    public int CompareTo(Answer other)
    {
        if (other == null)
            return 1;

        return AnswerId.CompareTo(other.AnswerId);
    }

    public object Clone()
    {
        return new Answer(AnswerId, AnswerText);
    }
}

#endregion

#region Question

abstract class Question : ICloneable, IComparable<Question>
{
    public string Header { get; set; }
    public string Body { get; set; }
    public decimal Mark { get; set; }

    public Answer[] AnswerList { get; set; }
    public Answer RightAnswer { get; set; }

    protected Question(string header, string body, decimal mark,
                     Answer[] answerList, Answer rightAnswer)
    {
        Header = header;
        Body = body;
        Mark = mark;
        AnswerList = answerList;
        RightAnswer = rightAnswer;
    }

    public abstract void ShowQuestion();

    public virtual void DisplayAnswers()
    {
        foreach (Answer answer in AnswerList)
            Console.WriteLine(answer);
    }

    public override string ToString()
    {
        return $"{Header}\n{Body}\nMark: {Mark}";
    }

    public int CompareTo(Question other)
    {
        if (other == null)
            return 1;

        return Mark.CompareTo(other.Mark);
    }

    public virtual object Clone()
    {
        Question clonedQuestion = (Question)MemberwiseClone();

        clonedQuestion.AnswerList = new Answer[AnswerList.Length];

        for (int i = 0; i < AnswerList.Length; i++)
        {
            clonedQuestion.AnswerList[i] = (Answer)AnswerList[i].Clone();
        }

        clonedQuestion.RightAnswer = (Answer)RightAnswer.Clone();

        return clonedQuestion;
    }
}

#endregion

#region TrueFalseQuestion

class TrueFalseQuestion : Question
{
    public TrueFalseQuestion(string header, string body, decimal mark,
                            Answer[] answerList, Answer rightAnswer)
        : base(header, body, mark, answerList, rightAnswer)
    {
    }

    public override void ShowQuestion()
    {
        Console.WriteLine(this);
        DisplayAnswers();
    }
}

#endregion

#region MCQQuestion

class MCQQuestion : Question
{
    public MCQQuestion(string header, string body, decimal mark,
                      Answer[] answerList, Answer rightAnswer)
        : base(header, body, mark, answerList, rightAnswer)
    {
    }

    public override void ShowQuestion()
    {
        Console.WriteLine(this);
        DisplayAnswers();
    }
}

#endregion

#region Exam

abstract class Exam : ICloneable, IComparable<Exam>
{
    public int Time { get; set; }
    public int NumberOfQuestions { get; set; }

    public Question[] Questions { get; set; }

    protected Exam(int time, int numberOfQuestions)
    {
        Time = time;
        NumberOfQuestions = numberOfQuestions;
        Questions = new Question[numberOfQuestions];
    }

    public abstract void ShowExam();

    public virtual object Clone()
    {
        Exam clonedExam = (Exam)MemberwiseClone();

        clonedExam.Questions = new Question[Questions.Length];

        for (int i = 0; i < Questions.Length; i++)
        {
            clonedExam.Questions[i] = (Question)Questions[i].Clone();
        }

        return clonedExam;
    }

    public int CompareTo(Exam other)
    {
        if (other == null)
            return 1;

        return Time.CompareTo(other.Time);
    }

    public override string ToString()
    {
        return $"Exam Time: {Time} Minutes\nNumber of Questions: {NumberOfQuestions}";
    }
}

#endregion

#region FinalExam

class FinalExam : Exam
{
    public FinalExam(int time, int numberOfQuestions)
        : base(time, numberOfQuestions)
    {
    }

    public override void ShowExam()
    {
        decimal totalGrade = 0;
        decimal studentGrade = 0;

        Console.WriteLine("========== Final Exam ==========");
        Console.WriteLine(this);

        for (int i = 0; i < Questions.Length; i++)
        {
            Question question = Questions[i];

            Console.WriteLine($"\nQuestion {i + 1}");
            question.ShowQuestion();

            Console.Write("Your Answer (Enter Answer ID): ");
            int studentAnswer;

            while (!int.TryParse(Console.ReadLine(), out studentAnswer))
            {
                Console.Write("Enter a valid number: ");
            }

            totalGrade += question.Mark;

            if (studentAnswer == question.RightAnswer.AnswerId)
                studentGrade += question.Mark;
        }

        Console.WriteLine("\n========== Final Results ==========");
        Console.WriteLine($"Your Grade: {studentGrade} / {totalGrade}");

        Console.WriteLine("\nQuestions and Correct Answers:");

        foreach (Question question in Questions)
        {
            question.ShowQuestion();
            Console.WriteLine($"Correct Answer: {question.RightAnswer.AnswerText}");
            Console.WriteLine("--------------------------------");
        }
    }
}

#endregion

#region PracticalExam

class PracticalExam : Exam
{
    public PracticalExam(int time, int numberOfQuestions)
        : base(time, numberOfQuestions)
    {
    }

    public override void ShowExam()
    {
        Console.WriteLine("========== Practical Exam ==========");
        Console.WriteLine(this);

        for (int i = 0; i < Questions.Length; i++)
        {
            Question question = Questions[i];

            Console.WriteLine($"\nQuestion {i + 1}");
            question.ShowQuestion();

            Console.Write("Your Answer (Enter Answer ID): ");
            int studentAnswer;

            while (!int.TryParse(Console.ReadLine(), out studentAnswer))
            {
                Console.Write("Enter a valid number: ");
            }
        }

        Console.WriteLine("\n========== Correct Answers ==========");

        foreach (Question question in Questions)
        {
            question.ShowQuestion();
            Console.WriteLine($"Correct Answer: {question.RightAnswer.AnswerText}");
            Console.WriteLine("--------------------------------");
        }
    }
}

#endregion

#region Subject

class Subject
{
    public int SubjectId { get; set; }
    public string SubjectName { get; set; }
    public Exam Exam { get; set; }

    public Subject(int subjectId, string subjectName)
        : this(subjectId, subjectName, null)
    {
    }

    public Subject(int subjectId, string subjectName, Exam exam)
    {
        SubjectId = subjectId;
        SubjectName = subjectName;
        Exam = exam;
    }

    public void CreateExam()
    {
        Console.WriteLine("Choose Exam Type:");
        Console.WriteLine("1. Final Exam");
        Console.WriteLine("2. Practical Exam");

        int examType;

        while (!int.TryParse(Console.ReadLine(), out examType) ||
               (examType != 1 && examType != 2))
        {
            Console.Write("Choose 1 or 2: ");
        }

        Console.Write("Enter Exam Time in Minutes: ");
        int time;

        while (!int.TryParse(Console.ReadLine(), out time) || time <= 0)
        {
            Console.Write("Enter a valid time: ");
        }

        Console.Write("Enter Number of Questions: ");
        int numberOfQuestions;

        while (!int.TryParse(Console.ReadLine(), out numberOfQuestions) ||
               numberOfQuestions <= 0)
        {
            Console.Write("Enter a valid number: ");
        }

        if (examType == 1)
            Exam = new FinalExam(time, numberOfQuestions);
        else
            Exam = new PracticalExam(time, numberOfQuestions);

        for (int i = 0; i < numberOfQuestions; i++)
        {
            Console.WriteLine($"\nCreating Question {i + 1}");

            Console.WriteLine("1. True / False");
            Console.WriteLine("2. MCQ");

            int questionType;

            while (!int.TryParse(Console.ReadLine(), out questionType) ||
                   questionType < 1 || questionType > 2)
            {
                Console.Write("Choose 1 or 2: ");
            }

            if (Exam is PracticalExam)
                questionType = 2;

            Console.Write("Enter Question Header: ");
            string header = Console.ReadLine();

            Console.Write("Enter Question Body: ");
            string body = Console.ReadLine();

            Console.Write("Enter Question Mark: ");
            decimal mark;

            while (!decimal.TryParse(Console.ReadLine(), out mark) || mark <= 0)
            {
                Console.Write("Enter a valid mark: ");
            }

            Answer[] answers;

            if (questionType == 1)
            {
                answers = new Answer[]
                {
                    new Answer(1, "True"),
                    new Answer(2, "False")
                };
            }
            else
            {
                Console.Write("Enter Number of Answers: ");
                int answerCount;

                while (!int.TryParse(Console.ReadLine(), out answerCount) ||
                       answerCount < 2)
                {
                    Console.Write("Enter at least 2 answers: ");
                }

                answers = new Answer[answerCount];

                for (int j = 0; j < answerCount; j++)
                {
                    Console.Write($"Enter Answer {j + 1}: ");
                    answers[j] = new Answer(j + 1, Console.ReadLine());
                }
            }

            Console.WriteLine("Available Answers:");

            foreach (Answer answer in answers)
                Console.WriteLine(answer);

            Console.Write("Enter Right Answer ID: ");
            int rightAnswerId;

            while (!int.TryParse(Console.ReadLine(), out rightAnswerId) ||
                   rightAnswerId < 1 || rightAnswerId > answers.Length)
            {
                Console.Write("Enter a valid Answer ID: ");
            }

            Answer rightAnswer = answers[rightAnswerId - 1];

            if (questionType == 1)
            {
                Exam.Questions[i] = new TrueFalseQuestion(
                    header, body, mark, answers, rightAnswer);
            }
            else
            {
                Exam.Questions[i] = new MCQQuestion(
                    header, body, mark, answers, rightAnswer);
            }
        }
    }

    public override string ToString()
    {
        return $"Subject ID: {SubjectId}\nSubject Name: {SubjectName}";
    }
}

#endregion

#region Program

class Program
{
    static void Main()
    {
        Subject subject = new Subject(1, "C#");

        Console.WriteLine(subject);

        subject.CreateExam();

        Console.Clear();

        subject.Exam.ShowExam();
    }
}

#endregion

