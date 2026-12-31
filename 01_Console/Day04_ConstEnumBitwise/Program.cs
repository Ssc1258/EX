namespace Day04_ConstEnumBitwise
{
class Program
{
    enum JobType
    {
        전사 = 1,
        궁수,
        마법사,
        도적,
        거너,
        None
    }

    enum WeaponType
    {
        검,
        활,
        지팡이,
        칼,
        총
    }

    [Flags]
    enum StatusEffect
    {
        없음      = 0,
        독    = 1 << 0,
        화상    = 1 << 1,
        빙결  = 1 << 2,
        기절      = 1 << 3,

        All = 없음 | 독 | 화상 | 빙결 | 기절
    }

    // RPG 직업 선택기
    // 직업을  enum으로 만들고 직업 선택에 따라. 설명과, 스터이터스, HP/MP가 다르게 출력이 되도록 만들어보기

    static void Main(string[] args)
    {
        Random random = new Random();

        StatusEffect currentStatus = (StatusEffect)random.Next(0, 4);

        Console.Write("직업을 선택하세요(1.전사 2.궁수 3.마법사 4.도적 5.거너): ");
        string inputJob = Console.ReadLine() ?? "";

        if( Enum.TryParse<JobType>(inputJob, true, out JobType seleectedJob)
                && Enum.IsDefined(typeof(JobType), seleectedJob)    // Unity 6.7에서 가능
                && seleectedJob != JobType.None)
            {
                WeaponType weapon = seleectedJob switch
                {
                    JobType.전사    => WeaponType.검,
                    JobType.궁수    => WeaponType.활,
                    JobType.마법사  => WeaponType.지팡이,
                    JobType.도적    => WeaponType.칼,
                    JobType.거너    => WeaponType.총,
                    _ => WeaponType.검
                };

                string explan = seleectedJob switch
                {
                  JobType.전사 => "높은 체력과 강력한 근접 공격력을 지닌 전투의 달인.",  
                  JobType.궁수 => "먼 거리에서 정확한 화살 공격으로 적을 제압하는 사냥꾼.",  
                  JobType.마법사 => "강력한 마법을 사용하여 적에게 광역 피해를 주는 마법사.",  
                  JobType.도적 => "빠른 이동과 날렵한 공격으로 적을 기습하는 암살자.",  
                  JobType.거너 => "다양한 총기를 활용하여 원거리에서 적을 공격하는 사수.", 
                  _ => "없음"
                };

                string hp = seleectedJob switch
                {
                  JobType.전사 => "100",  
                  JobType.궁수 => "70",  
                  JobType.마법사 => "60",  
                  JobType.도적 => "80",  
                  JobType.거너 => "75",
                  _ => "없음"
                };

                string mp = seleectedJob switch
                {
                  JobType.전사 => "50",  
                  JobType.궁수 => "100",  
                  JobType.마법사 => "110",  
                  JobType.도적 => "80",  
                  JobType.거너 => "80",  
                  _ => "없음"
                };

                Console.WriteLine("");
                Console.WriteLine($"직업:   {seleectedJob}");
                Console.WriteLine($"무기:   {weapon}");
                Console.WriteLine($"설명:   {explan}");
                Console.WriteLine($"HP/MP:  {hp}/{mp}");
                Console.WriteLine($"상태:   {currentStatus}");

            }
            else
            {
                Console.WriteLine("존재하지 않는 직업입니다.");
            }

    // 캐릭터 상태 이상 매니저
    // [1] 상태 추가  [2] 상태 해제  [3] 상태 토글  [4] 전체 초기화  [0] 종료
    // 위 메뉴에 따라 동작처리

    bool isRunning = true;

    while (isRunning)
    {
        Console.WriteLine("\n캐릭터 상태 이상 매니저: [1] 상태 추가  [2] 상태 해제  [3] 상태 토글  [4] 전체 초기화  [0] 종료");
        Console.Write("메뉴 선택 : ");

        string? menu = Console.ReadLine();

        switch (menu)
        {
            case "1":
                Console.WriteLine("추가할 상태를 선택하세요.");
                Console.WriteLine("1. 독  2. 화상  3. 빙결  4. 기절");
                Console.Write("선택 : ");

                string statusInput = Console.ReadLine() ?? "";

                StatusEffect selectedStatus = statusInput switch
                {
                    "1" => StatusEffect.독,
                    "2" => StatusEffect.화상,
                    "3" => StatusEffect.빙결,
                    "4" => StatusEffect.기절,
                    _ => StatusEffect.없음
                };

                if (selectedStatus == StatusEffect.없음)
                {
                    Console.WriteLine("잘못된 상태입니다.");
                    break;
                }

                currentStatus |= selectedStatus;

                Console.WriteLine($"{selectedStatus} 상태가 추가되었습니다.");
                break;


            case "2":
                Console.WriteLine("해제할 상태를 선택하세요.");
                Console.WriteLine("1. 독  2. 화상  3. 빙결  4. 기절");
                Console.Write("선택 : ");

                statusInput = Console.ReadLine() ?? "";

                selectedStatus = statusInput switch
                {
                    "1" => StatusEffect.독,
                    "2" => StatusEffect.화상,
                    "3" => StatusEffect.빙결,
                    "4" => StatusEffect.기절,
                    _ => StatusEffect.없음
                };

                if (selectedStatus == StatusEffect.없음)
                {
                    Console.WriteLine("잘못된 상태입니다.");
                    break;
                }

                currentStatus &= ~selectedStatus;

                Console.WriteLine($"{selectedStatus} 상태가 해제되었습니다.");
                break;


            case "3":
                Console.WriteLine("토글할 상태를 선택하세요.");
                Console.WriteLine("1. 독  2. 화상  3. 빙결  4. 기절");
                Console.Write("선택 : ");

                statusInput = Console.ReadLine() ?? "";

                selectedStatus = statusInput switch
                {
                    "1" => StatusEffect.독,
                    "2" => StatusEffect.화상,
                    "3" => StatusEffect.빙결,
                    "4" => StatusEffect.기절,
                    _ => StatusEffect.없음
                };

                if (selectedStatus == StatusEffect.없음)
                {
                    Console.WriteLine("잘못된 상태입니다.");
                    break;
                }

                currentStatus ^= selectedStatus;

                Console.WriteLine($"{selectedStatus} 상태가 토글되었습니다.");
                break;


            case "4":
                currentStatus = StatusEffect.없음;

                Console.WriteLine("모든 상태 이상이 초기화되었습니다.");
                break;


            // 0 종료
            case "0":
                isRunning = false;

                Console.WriteLine("프로그램을 종료합니다.");
                break;


            default:
                Console.WriteLine("잘못된 메뉴입니다.");
                break;
        }

        Console.WriteLine($"현재 상태: {currentStatus}");
}
}
}
}
