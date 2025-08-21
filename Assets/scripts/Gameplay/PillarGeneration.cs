using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//pillar node
public class node{

    public node next;
    public GameObject pill;
    public float height;

    public node(){
        next = null;
        pill = null;
        height = 0;
    }   
    public node getNext(){
        return next;
    }
    public void setNext(node nextOne){
        next = nextOne;
    }

    public void setPill(GameObject p){
        pill = p;
    }

    public void move(){
        pill.transform.Translate(Vector3.up * Time.deltaTime * 50, Space.World);
    }
    public bool check(){
        if (pill.transform.position.y < height){
            return false;
        }
        else{
            return true;
        }
    }
    public void setHeight(float H){
        height = H;
    }

}

//to keep list of moving pillars
public class linkedList
{
    public node head;
    public node tail;
    public int size;

    public linkedList(){
        size = 0;
    }

    public void iterateAndChange(){
        if (size > 0){
            node current = head;
            while(current != tail){
                current.move();
                current = current.getNext();
            }
            
            current.move();
            if (current.check()){
                deleteTail();
            }
            
        }
    }

         
    public void deleteTail(){
        if (size > 1){

        node current = head;
        while(current.getNext() != tail){
            current = current.getNext();
        }
        current.setNext(null);
        tail = current;
        size--;
        }

        else{
            head = null;
            tail = null;
            size--;
        }
        
    }

    public float getRef(){
        return head.height;
    }

    public void addToHead(GameObject pill, float h){
        if (size < 1){
            node N = new node();
            N.setHeight(h);
            N.setPill(pill);
            head = N;
            tail = N;
            
        }
        else if (size < 2) {
            node N = new node();
            N.setHeight(h);
            N.setPill(pill);
            N.setNext(head);
            tail = head;
            head = N;
        }
        else{
            node N = new node();
            N.setHeight(h);
            N.setPill(pill);
            N.setNext(head);
            head = N;

        }
        size++;

    }

    

}

//generate pillars and gems
public class PillarGeneration : MonoBehaviour
{
    public GameObject Camera;
    public GameObject refPill;
    public GameObject pillar;
    public GameObject Gem;
    public GameObject EndGem;
    private Vector3[] pillars;
    private GameObject newPillarObj;
    private GameObject newGemObj;
    private int pillarMoveIndex;
    private int pillarReference;
    private float newHeight;
    private Vector3 newPillarPos;
    private float randomX;
    private float randomY;
    private float randomZ;
    private linkedList movingPill = new linkedList();
    private int newPillarNum = 0;
    private bool noGems = true;

    private void addPillar (bool isFirst) {

            randomZ = Random.Range(2.0f, 5.5f);

            if (isFirst){ 
                randomY = Random.Range(-1.0f, 1.0f);
                randomX = Random.Range(refPill.transform.position.x - 2f, refPill.transform.position.x + 2f);
            } 
            else {
                randomX = Random.Range(refPill.transform.position.x - 3f, refPill.transform.position.x + 3f);
                
                if (refPill.transform.position.y > 6.5f){
                    randomY = Random.Range(-2.0f, 0.0f);
                }else if (refPill.transform.position.y > 2f){
                    randomY = Random.Range(-2.5f, 2.5f);
                } else {
                    randomY = Random.Range(0.0f, 2.5f);
                }
            }

            if (movingPill.size < 1)
            {
                newPillarPos = new Vector3(randomX,randomY + refPill.transform.position.y , randomZ + refPill.transform.position.z);
                newHeight = refPill.transform.position.y + randomY;
            }
            else
            {
                newPillarPos = new Vector3(randomX, randomY + refPill.transform.position.y , randomZ + refPill.transform.position.z);
                newHeight = movingPill.getRef() + randomY;
            }
            
            pillars[newPillarNum] = newPillarPos;
            newPillarNum++;
            newPillarObj = (GameObject) Instantiate(pillar, newPillarPos, Quaternion.Euler(0f, 0f, 0f));
            

            refPill = newPillarObj;
    }

    private void addGem (bool FinalGem) {
        if (FinalGem){
            Vector3 randomPill = pillars[9];
            float gemX = randomPill.x;
            float gemY = randomPill.y + (pillar.transform.localScale.y/2)+1;
            float gemZ = randomPill.z;
            Vector3 newGemPos = new Vector3(gemX, gemY, gemZ);
            newGemObj = (GameObject) Instantiate(EndGem, newGemPos, Quaternion.Euler(-90f, 0f, 0f));
        } else {
            Vector3 randomPill = pillars[Random.Range(4, 6)];
            float gemX = randomPill.x;
            float gemY = randomPill.y + (pillar.transform.localScale.y/2)+1;
            float gemZ = randomPill.z;
            Vector3 newGemPos = new Vector3(gemX, gemY, gemZ);
            newGemObj = (GameObject) Instantiate(Gem, newGemPos, Quaternion.Euler(-90f, 0f, 0f));
        }
        
    }

    void Start()
    {
        newHeight = refPill.transform.position.y;
        pillars = new Vector3[10];
        
        addPillar(true);
        for (int i = 0; i < 9; i++)
        {
            addPillar(false);
            
        }
    }



    void Update()
    {
        movingPill.iterateAndChange();

        if (movingPill.size<1 && noGems){
            addGem(false);
            addGem(true);
            noGems = false;
            
        }
    }
}
