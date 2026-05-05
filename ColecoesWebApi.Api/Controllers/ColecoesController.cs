using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;

namespace ColecoesWebApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ColecoesController : ControllerBase
{
    [HttpGet("arrays")]
    public IActionResult GetArrays()
    {
        // 1. Array Simples (Funciona normal)
        int[] numeros = new int[5];
        string[] nomes = { "Ana", "Bruno", "Carlos" };

        // 2. Matriz Multidimensional (O que causa o erro no Swagger/JSON)
        int[,] matrizOriginal = new int[3, 3];
        matrizOriginal[0, 0] = 1;

        // CORREÇÃO: Para a API não quebrar, convertemos para um formato que o JSON entenda
        var matrizParaJson = new int[][]
        {
        new int[] { matrizOriginal[0,0], matrizOriginal[0,1], matrizOriginal[0,2] },
        new int[] { matrizOriginal[1,0], matrizOriginal[1,1], matrizOriginal[1,2] },
        new int[] { matrizOriginal[2,0], matrizOriginal[2,1], matrizOriginal[2,2] }
        };

        return Ok(new
        {
            Mensagem = "Arrays e Matrizes",
            Numeros = numeros,
            Nomes = nomes,
            Matriz = matrizParaJson // Retornando a versão convertida
        });
    }


    [HttpGet("lists")]
    public IActionResult GetLists()
    {
        var frutas = new List<string>();
        var numeros = new List<int> { 1, 2, 3 };
        var preAlocada = new List<int>(capacity: 100);

        frutas.Add("Maçã");
        frutas.AddRange(new[] { "Banana", "Pera" });
        frutas.Insert(0, "Abacate");

        bool existe = frutas.Contains("Maçã");
        int idx = frutas.IndexOf("Banana");

        frutas.Remove("Pera");
        frutas.RemoveAt(0);

        var filtradas = frutas.Where(f => f.StartsWith("B")).ToList();
        frutas.TrimExcess();

        return Ok(new { frutas, numeros, existe, idx, filtradas });
    }

    [HttpGet("dictionaries")]
    public IActionResult GetDictionaries()
    {
        var idades = new Dictionary<string, int>();
        var estoque = new Dictionary<string, int>
        {
            ["Maçã"] = 50,
            ["Banana"] = 30
        };

        idades["Ana"] = 25;
        idades["Bruno"] = 30;
        idades.TryAdd("Carlos", 28);

        idades.TryGetValue("Ana", out int idadeAna);
        bool temChave = idades.ContainsKey("Bruno");
        bool temValor = idades.ContainsValue(28);

        idades.Remove("Carlos");
        idades.TryAdd("Diana", 22);

        return Ok(new { idades, estoque, idadeAna, temChave, temValor });
    }

    [HttpGet("hashset")]
    public IActionResult GetHashSet()
    {
        var linguagens = new HashSet<string> { "C#", "Java", "Python" };
        linguagens.Add("Go");
        linguagens.Add("C#");

        var outras = new HashSet<string> { "Python", "Rust", "Go" };
        
        var intersecao = new HashSet<string>(linguagens);
        intersecao.IntersectWith(outras);

        var uniao = new HashSet<string>(linguagens);
        uniao.UnionWith(outras);

        var diferenca = new HashSet<string>(linguagens);
        diferenca.ExceptWith(outras);

        return Ok(new { linguagens, intersecao, uniao, diferenca });
    }

    [HttpGet("queue")]
    public IActionResult GetQueue()
    {
        var fila = new Queue<string>();
        fila.Enqueue("Primeiro");
        fila.Enqueue("Segundo");
        fila.Enqueue("Terceiro");

        string espiada = fila.Peek();
        string removido = fila.Dequeue();

        return Ok(new { espiada, removido, restante = fila });
    }

    [HttpGet("stack")]
    public IActionResult GetStack()
    {
        var pilha = new Stack<int>();
        pilha.Push(1);
        pilha.Push(2);
        pilha.Push(3);

        int espiada = pilha.Peek();
        int removido = pilha.Pop();

        return Ok(new { espiada, removido, restante = pilha });
    }

    [HttpGet("linkedlist")]
    public IActionResult GetLinkedList()
    {
        var lista = new LinkedList<int>();
        lista.AddLast(1);
        lista.AddLast(2);
        lista.AddFirst(0);

        var no2 = lista.Find(2);
        if (no2 != null)
        {
            lista.AddAfter(no2, 3);
            lista.AddBefore(no2, 10);
            lista.Remove(no2);
        }

        return Ok(lista);
    }

    [HttpGet("sorted")]
    public IActionResult GetSorted()
    {
        var sortedDict = new SortedDictionary<string, int>
        {
            ["Banana"] = 2,
            ["Maçã"] = 5,
            ["Abacate"] = 1,
        };

        var sortedList = new SortedList<int, string>();
        sortedList.Add(3, "Três");
        sortedList.Add(1, "Um");
        sortedList.Add(2, "Dois");

        return Ok(new { sortedDict, sortedListKeys = sortedList.Keys, sortedListValues = sortedList.Values });
    }

    [HttpGet("concurrent")]
    public IActionResult GetConcurrent()
    {
        var contadores = new ConcurrentDictionary<string, int>();
        contadores.TryAdd("página1", 0);

        contadores.AddOrUpdate(
            key: "página1",
            addValue: 1,
            updateValueFactory: (key, valorAtual) => valorAtual + 1
        );

        int valor = contadores.GetOrAdd("página2", 0);

        Parallel.For(0, 100, i =>
        {
            contadores.AddOrUpdate("hits", 1, (k, v) => v + 1);
        });

        return Ok(contadores);
    }

    [HttpGet("ienumerable")]
    public IActionResult GetIEnumerable()
    {
        IEnumerable<int> numeros = new List<int> { 1, 2, 3, 4, 5 };
        IEnumerable<int> pares = numeros.Where(n => n % 2 == 0);

        static IEnumerable<int> GerarSequencia(int limite)
        {
            for (int i = 0; i < limite; i++)
                yield return i;
        }

        var primeiros = GerarSequencia(100).Take(3).ToList();

        return Ok(new { pares, primeiros });
    }

    [HttpGet("span-memory")]
    public IActionResult GetSpanMemory()
    {
        int[] dados = { 1, 2, 3, 4, 5 };
        Span<int> span = dados.AsSpan();
        Span<int> meio = span.Slice(1, 3);
        meio[0] = 99;

        Memory<int> mem = new Memory<int>(dados);
        Memory<int> segmento = mem.Slice(1, 3);

        return Ok(new { originalAlterado = dados, segmentoMemory = segmento.ToArray() });
    }
}
