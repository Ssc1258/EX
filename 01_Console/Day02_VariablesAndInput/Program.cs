using System.Text;

namespace Day02_VariablesAndInput
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Day02");

            //1. 자기소개 입출력 프로그램
            //이름, 나이, 사는 곳을 각각 Console.Write + Console.ReadLine으로 입력받기
            //나이는 int.Parse (또는 int.TryParse)로 숫자로 변환해서 저장
            //문자열 보간($"")을 사용해 한 줄로 출력 (예: 저는 서울에 사는 홍길동(25살)입니다. 내년에는 26살이 됩니다.)

            Console.WriteLine("\nChapter 1");
            int age = 0;

            Console.Write("이름: ");
            string? name = Console.ReadLine();

            Console.Write("나이: ");
            string? inputAge = Console.ReadLine();
            int.TryParse(inputAge, out age);

            Console.Write("사는 곳: ");
            string? home = Console.ReadLine();

            Console.WriteLine($"저는 {home}에 사는 {name}({age}살) 입니다. 내년에는 {age + 1}살이 됩니다.");

            //2. 캐릭터 상태창 만들기
            //캐릭터 이름(string), 레벨(int), 현재 경험치(float), 스킬 사용 가능 여부(bool) 변수를 만들고 값 저장 (직접 대입 또는 입력받기)
            //경험치는 소수점 첫째 자리까지(:F1) 표시되도록 문자열 보간으로 출력
            //출력 예시: [전사] 홍길동은(는) 12레벨이고 67.5%의 경험치를 가지고 있습니다. (스킬 준비: True)

            Console.WriteLine("\nChapter 2");

            string characterName = "궁수";
            int level = 7;
            float currentExp = 78.5678f;
            bool canSkill = true;

            Console.WriteLine($"[{characterName}] {name}은(는) {level}레벨이고 {currentExp:F1}의 경험치를 가지고 있습니다. (스킬 준비: {canSkill})");

            //3. RPG 데미지 & HP 비율 계산기
            //플레이어 공격력(int), 몬스터 방어력(int), 몬스터 최대 HP(int)를 입력받기
            //기본 데미지 = 공격력 - 방어력
            //치명타 데미지 = 기본 데미지 * 1.5f (float로 계산)
            //치명타 공격을 1회 맞은 뒤 몬스터의 남은 HP와 남은 HP 비율(%)을 계산해 소수점 둘째 자리(:F2)까지 출력
            //정수 나눗셈(남은HP / 최대HP)이 0이 되지 않도록 실수 나눗셈 주의!

            Console.WriteLine("\nChapter 3");
            int player = 0;
            float critical = 0;
            int monster = 0;
            int monsterHP = 0;


            Console.Write("플레이어 공격력: ");
            string? playerDamage = Console.ReadLine();
            player = int.Parse(playerDamage);

            Console.Write("몬스터 방어력: ");
            string? monsterDefence = Console.ReadLine();
            monster = int.Parse(monsterDefence);

            Console.Write("몬스터 최대 HP: ");
            string? monsterMaxHp = Console.ReadLine();
            monsterHP = int.Parse(monsterMaxHp);

            critical = (player - monster) * 1.5f;

            Console.WriteLine($"기본 데미지: {player - monster}");
            Console.WriteLine($"치명타 데미지: {critical}");
            Console.WriteLine($"Monster 남은 HP: {monsterHP - critical} 남은 HP 비율(%): {((monsterHP - critical) / monsterHP) * 100:F2}%");

            //4. 시간 변환기
            //총 초(예: 3665)를 정수로 입력받아 01시간 01분 05초 형태로 변환해 출력 (/와 % 연산자, :D2 서식 활용
            Console.WriteLine("\nChapter 4");

            int sec = 0;

            string? second = Console.ReadLine();
            Console.Write("초: ");
            sec = int.Parse(second);

            int hour = 0;
            int minute = 0;
            int ss = 0;

            hour = sec / 3600;
            minute = (sec % 3600) / 60;
            ss = sec % 60;

            Console.WriteLine($"{hour:D2}시간 {minute:D2}분 {ss:D2}초");

            //5. 자판기
            //보유 골드(int)와 포션 1개 가격(int)을 입력받아 최대 몇 개 살 수 있는지와 사고 남은 골드를 출력

            Console.WriteLine("\nChapter 5");

            int gold = 0;
            int potion = 0;

            Console.Write("보유골드: ");
            string? currentGold = Console.ReadLine();
            gold = int.Parse(currentGold);

            Console.Write("포션 가격: ");
            string? potionGold = Console.ReadLine();
            potion = int.Parse(potionGold);

            Console.WriteLine($"포션 구매 최대 {gold / potion}개 남은 골드 {gold % potion}G");

            Console.ReadKey();
        }
    }
}