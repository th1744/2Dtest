
using UnityEngine;

public class ClassExample : MonoBehaviour
{
    // ===========================
    // 1. 부모 클래스 Human
    // ===========================
    class Human
    {
        public string name;
        public int age;
        public float height;
        protected string address;

        // 캡슐화 - Property
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        public float Height
        {
            get { return height; }
            set { height = value; }
        }

        public int GetAge()
        {
            return age;
        }

        public void SetAge(int age)
        {
            this.age = age;
        }

        // 기본 생성자
        public Human()
        {
        }

        // 매개변수가 있는 생성자
        public Human(string _name, int _age, float _height)
        {
            name = _name;
            age = _age;
            height = _height;
            address = "Busan";
        }

        public void Eat()
        {
            Debug.Log("eat");
        }

        public virtual void Walk()
        {
            Debug.Log("Human walk");
        }

        public void Sleep()
        {
            Debug.Log("sleep");
        }
    }

    // ===========================
    // 2. 자식 클래스 Adult
    // ===========================
    class Adult : Human
    {
        // 부모 생성자 호출
        public Adult(string _name, int _age, float _height)
            : base(_name, _age, _height)
        {
        }

        // protected 멤버 접근
        public void PrintAddress()
        {
            Debug.Log(address);
        }

        // 부모의 Age 속성과 이름이 같은 필드
        public new int Age;

        // base 키워드
        public void SetBaseAge(int age)
        {
            base.age = age;
        }

        public int GetBaseAge()
        {
            return base.age;
        }

        // 메서드 오버라이딩
        public override void Walk()
        {
            Debug.Log("Adult walk");
        }
    }

    // ===========================
    // 3. 자식 클래스 Baby
    // ===========================
    class Baby : Human
    {
        public Baby(string _name, int _age, float _height)
            : base(_name, _age, _height)
        {
        }

        public override void Walk()
        {
            Debug.Log("Baby walk");
        }
    }

    // ===========================
    // 4. Unity 실행
    // ===========================
    void Start()
    {
        // 캡슐화 실습
        Debug.Log("=== 캡슐화 ===");

        Human alice = new Human("alice", 23, 160);

        alice.Age = 15;
        Debug.Log(alice.Age);

        alice.SetAge(20);
        Debug.Log(alice.GetAge());


        // 상속 실습
        Debug.Log("=== 상속 ===");

        Adult john = new Adult("john", 28, 173);
        Baby lisa = new Baby("lisa", 3, 95);

        Debug.Log(john.age);
        lisa.Sleep();

        john.PrintAddress();


        // this와 base 실습
        Debug.Log("=== this / base ===");

        Adult maria = new Adult("maria", 10, 120);

        maria.Age = 1;
        maria.SetBaseAge(2);

        Debug.Log(maria.Age);
        Debug.Log(maria.GetBaseAge());


        // 암시적 형변환
        Debug.Log("=== 암시적 형변환 ===");

        Adult adult = new Adult("tom", 30, 175);
        Human human = adult;

        Debug.Log(human.Name);


        // 명시적 형변환
        Debug.Log("=== 명시적 형변환 ===");

        Human jason = new Adult("jason", 32, 172);
        Adult castAdult = (Adult)jason;

        Debug.Log(castAdult.Name);


        // as 연산자
        Debug.Log("=== as 연산자 ===");

        Human paul = new Human("paul", 3, 90);
        Baby baby = paul as Baby;

        if (baby == null)
        {
            Debug.Log("형변환 실패");
        }
        else
        {
            Debug.Log("형변환 성공");
        }


        // as 연산자 성공 사례
        Human alexis = new Adult("alexis", 23, 155);
        Adult adultAlexis = alexis as Adult;

        if (adultAlexis == null)
        {
            Debug.Log("형변환 실패");
        }
        else
        {
            Debug.Log("형변환 성공");
        }


        // is 연산자
        Debug.Log("=== is 연산자 ===");

        Debug.Log(alexis is Adult);
        Debug.Log(alexis is Baby);


        // 다형성 - 오버라이딩
        Debug.Log("=== 다형성 ===");

        Human person1 = new Human("human", 20, 170);
        Human person2 = new Adult("adult", 30, 180);
        Human person3 = new Baby("baby", 2, 90);

        person1.Walk();
        person2.Walk();
        person3.Walk();
    }

    void Update()
    {
    }
}
