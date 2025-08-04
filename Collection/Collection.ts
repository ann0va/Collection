class ListNode<TKey,TValue>{
    public readonly Key:TKey;
    public Value:TValue;
    public next: ListNode<TKey,TValue> | null = null;
    public prev: ListNode<TKey,TValue> | null = null;
    
    constructor(key:TKey, value:TValue){
        
        this.Key = key;
        this.Value = value;
    }
}

class LinkedList<TKey,TValue> {
    private First: ListNode<TKey, TValue> | null = null;
    private count: number = 0;
    
      
    public add(key: TKey, value: TValue) {
        const node = new ListNode<TKey, TValue>(key, value);

        if (this.First === null) {
            this.First = node;
        } else {
            node.next = this.First;
            this.First.prev = node;
            this.First = node;
        }
        this.count++;
    }


    [Symbol.iterator](): Iterator<ListNode<TKey, TValue>> {
        let current = this.First;

        return {
            next: (): IteratorResult<ListNode<TKey, TValue>> => {
                if (current) {
                    const value = current;
                    current = current.next;
                    return {value, done: false};

                } else {
                    return {value: undefined as any, done: true}
                }
            }
        }
    }


}

function  main(){

    const cityList = new LinkedList<[string,string],string>();
    cityList.add(["2013","Kyiv"], "Ukraine");
    cityList.add(["2013","Brovary"],"Ukraine");
    cityList.add(["2014","Oberhausen"],"Germany");
    cityList.add(["2014","Odesa"],"Ukraine");
    cityList.add(["2014","Kiev"],"Ukraine");
    cityList.add(["2015","Kiev"],"Ukraine");
    cityList.add(["2016","Gdansk"],"Poland");
    cityList.add(["2016","Inglewood, CA"],"USA");
    cityList.add(["2017","Oxon Hill, MD"],"USA");
    cityList.add(["2017","Berlin"],"Germany");
    cityList.add(["2018","Riga"],"Latvia");
    cityList.add(["2018","Manchester"],"United Kingdom");
    cityList.add(["2019","Chicago"],"USA");
    cityList.add(["2020","London"],"UK");
    cityList.add(["2021","London"],"UK");
    cityList.add(["2022","Jeddah"],"Saudi Arabia");
    cityList.add(["2023","Wrocław"],"Poland");
    cityList.add(["2024","Riyadh"],"Saudi Arabia");
    cityList.add(["2025","London"],"UK");

    const searchCity = "London";
    const results = [...cityList].filter(x => x.Key[1].toLowerCase() === searchCity.toLowerCase());

    for ( const node of results){
        console.log(node.Key, node.Value);
    }
    
}

    
    

