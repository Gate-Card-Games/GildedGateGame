using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class BoardPrefabs
{

    [SerializeField] private GameObject start;

    [SerializeField] private GameObject end;

    [SerializeField] private GameObject path;
    private List<GameObject[,]> storedBoards = new List<GameObject[,]>();
    
    void initializeBoards()
    {

        //making the first board length 21
        GameObject[,] board = new GameObject[10, 10];

        board[0,0] = start; //1

        board[0, 1] = path; //2

        board[0, 2] = path; //3

        board[1, 2] = path; //4

        board[2, 2] = path; //5

        board[2, 3] = path; //6

        board[2, 4] = path; //7

        board[2, 5] = path; //8

        board[2, 6] = path; //9

        board[2, 7] = path; //10

        board[3, 7] = path; //11

        board[4, 7] = path; //12

        board[5, 7] = path; //13

        board[6, 7] = path; //14

        board[6, 6] = path; //15

        board[6, 5] = path; //16

        board[6, 4] = path; //17

        board[6, 3] = path; //18

        board[6, 2] = path; //19

        board[6, 1] = path; //20

        board[6, 0] = end; //21

        storedBoards.Add(board);

        //making the second board length 20

        board = new GameObject[10, 10];

        board[5, 8] = start; //1

        board[5, 9] = path; //2

        board[4, 9] = path; //3

        board[3, 9] = path; //4

        board[2, 9] = path; //5

        board[2, 8] = path; //6

        board[2, 7] = path; //7

        board[2, 6] = path; //8

        board[3, 6] = path; //9

        board[4, 6] = path; //10

        board[5, 6] = path; //11

        board[6, 6] = path; //12

        board[7, 6] = path; //13

        board[8, 6] = path; //14

        board[8, 5] = path; //15

        board[8, 4] = path; //16

        board[7, 4] = path; //17

        board[6, 4] = path; //18

        board[5, 4] = path; //19;

        board[4, 4] = end; //20

        storedBoards.Add(board);

        //making the third board length 21

        board = new GameObject[10, 10];

        board[9, 0] = start; //1

        board[8, 0] = path; //2

        board[7, 0] = path; //3

        board[6, 0] = path; //4

        board[6, 1] = path; //5

        board[6, 2] = path; //6

        board[7, 2] = path; //7

        board[8, 2] = path; //8

        board[9, 2] = path; //9

        board[9, 3] = path; //10

        board[9, 4] = path; //11

        board[8, 4] = path; //12

        board[7, 4] = path; //13

        board[6, 4] = path; //14

        board[6, 5] = path; //15

        board[6, 6] = path; //16

        board[7, 6] = path; //17

        board[8, 6] = path; //18

        board[9, 6] = path; //19

        board[9, 7] = path; //20

        board[9, 8] = end; //21

        storedBoards.Add(board);
    }

    public GameObject[,] getBoard()
    {
        return storedBoards[Random.Range(0, storedBoards.Count())];
    }

}
