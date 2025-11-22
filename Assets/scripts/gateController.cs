using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using UnityEngine;
using System;
using UnityEngine.UI;
using TMPro;

public class gateController : MonoBehaviour
{
    public Qbit qbit;
    public Transform targetGrid;     
    
    public Button xButton;
    public Button yButton;
    public Button zButton;
    public Button hButton;
    public Button sButton;
    public Button tButton;
    public Button ClearButton;


    static double h = 1/Math.Sqrt(2);

    static Complex[,] X = {
            { 0, 1 },
            { 1, 0 }
        };

    static Complex[,] Y = {
            { 0, new Complex(0, -1) },
            { new Complex(0, 1), 0 }
        };

    static Complex[,] Z = {
            { 1, 0 },
            { 0, -1 }
        };

    static Complex[,] H = {
            { h, h },
            { h, -h }
        };

    static Complex[,] S = {
            { 1, 0 },
            { 0, new Complex(0, 1) }
        };

    static Complex[,] T = {
            { 1, 0 },
            { 0, new Complex(h, h) }
        };


    private List<GameObject> appliedGates; // already applied gates' images

    void Start()
    {
        appliedGates = new List<GameObject>();
        // Assign button events
        xButton.onClick.AddListener(() => ApplyGate(X, xButton));
        yButton.onClick.AddListener(() => ApplyGate(Y, yButton));
        zButton.onClick.AddListener(() => ApplyGate(Z, zButton));
        hButton.onClick.AddListener(() => ApplyGate(H, hButton));
        sButton.onClick.AddListener(() => ApplyGate(S, sButton));
        tButton.onClick.AddListener(() => ApplyGate(T, tButton));
        ClearButton.onClick.AddListener(() => { qbit.ClearQuantumProgram(); deleteClones(); });
    }

    void ApplyGate(Complex[,] gate, Button sourceButton)
    {

        if (qbit.GetActionsLenght() >= 12)
            return;

        qbit.QuantumProgram += () => qbit.state = qbit.state.ApplyGate(gate);

        GameObject clone = Instantiate(sourceButton.gameObject, targetGrid);
        appliedGates.Add(clone);
        Destroy(clone.GetComponent<Button>());
    }
    
    void deleteClones()
    {
        foreach (var item in appliedGates)
        {
            Destroy(item);
        }
    }
}
