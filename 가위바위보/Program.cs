using System.ComponentModel;

class Program
{
    enum SRP
    {
        SCISSOR = 1,
        ROCK = 2,
        PAPER = 3,
    }

    static void Main()
    {
        // 변수 = 변할수 있는값
        // 상수 = 변하지 않는값

        // SCISSORS = 2; // 상수화(한번 초기화 하면)를 시키면 더이상 바꿀수 없음

        // enum = 상수들의 그룹
        


        Console.WriteLine("========================================");
        Console.WriteLine("가위 바위 보 게임 (1:가위, 2:바위, 3:보)");
        Console.WriteLine("========================================");

        // 컴퓨터 선택
        Random rand = new Random();
        int comChoice = rand.Next(1, 4);  // 1~3

        // 아래에 추가로 코드를 작성하여 프로그램을 완성해 주세요.
        Console.Write("선택하세요: ");

        int input = int.Parse(Console.ReadLine());

        // 컴퓨터 낸거 출력
        switch (comChoice)
        {
            case (int)SRP.SCISSOR:
                Console.WriteLine($"컴퓨터는 {SRP.SCISSOR}를 냈습니다.");
                break;
            case (int)SRP.ROCK:
                Console.WriteLine($"컴퓨터는 {SRP.ROCK}를 냈습니다.");
                break;
            case (int)SRP.PAPER:
                Console.WriteLine($"컴퓨터는 {SRP.PAPER}를 냈습니다.");
                break;
        }

        // 형변환 위에서 이미 했음
        //int inputInt = int.Parse(input);

        // 결과 출력
        if (input == (int)SRP.SCISSOR)
        {
            if (comChoice == (int)SRP.SCISSOR)
                Console.WriteLine("비겼습니다!");
            else if (comChoice == (int)SRP.ROCK)
                Console.WriteLine("컴퓨터가 이겼습니다.");
            else if (comChoice == (int)SRP.PAPER)
                Console.WriteLine("당신이 이겼습니다!");
        }
        else if (input == 2)
        {
            if (comChoice == 1)
                Console.WriteLine("당신이 이겼습니다!");
            else if (comChoice == 2)
                Console.WriteLine("비겼습니다!");
            else if (comChoice == 3)
                Console.WriteLine("컴퓨터가 이겼습니다!");
        }
        else if (input == 3)
        {
            if (comChoice == 1)
                Console.WriteLine("컴퓨터가 이겼습니다!");
            else if (comChoice == 2)
                Console.WriteLine("당신이 이겼습니다!");
            else if (comChoice == 3)
                Console.WriteLine("비겼습니다!");
        }
        else
        {
            Console.WriteLine("잘못된 입력입니다. 1~3 중 하나만 입력해주세요.");
        }


        // 결과 화면 예시
        /*
            ========================================
            가위 바위 보 게임 (1:가위, 2:바위, 3:보)
            ========================================
            선택하세요: 1
            컴퓨터는 보를 냈습니다.
            당신이 이겼습니다!

            ========================================
            가위 바위 보 게임 (1:가위, 2:바위, 3:보)
            ========================================
            선택하세요: 2
            컴퓨터는 보를 냈습니다.
            컴퓨터가 이겼습니다!

            ========================================
            가위 바위 보 게임 (1:가위, 2:바위, 3:보)
            ========================================
            선택하세요: 3
            컴퓨터는 보를 냈습니다.
            비겼습니다!

            ========================================
            가위 바위 보 게임 (1:가위, 2:바위, 3:보)
            ========================================
            선택하세요: 5
            컴퓨터는 보를 냈습니다.
            잘못된 입력입니다. 1~3 중 하나만 입력해주세요.
         */
    }
}