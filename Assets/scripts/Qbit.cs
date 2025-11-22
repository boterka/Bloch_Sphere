using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Numerics;
using System.Dynamic;
using System.Diagnostics;



public class Qbit : MonoBehaviour
{

    public Qubit state;
    

    public class Qubit
    {
        public Complex alpha;
        public Complex beta;

        public Qubit(Complex alpha, Complex beta)
        {
            this.alpha = alpha;
            this.beta = beta;
        }

        public Qubit ApplyGate(Complex[,] gate)
        {
            Complex newAlpha = gate[0, 0] * alpha + gate[0, 1] * beta;
            Complex newBeta = gate[1, 0] * alpha + gate[1, 1] * beta;

            return new Qubit(newAlpha, newBeta);
        }
    }


    public Transform blochArrow;

    private UnityEngine.Vector3 originalPosition;
    private UnityEngine.Quaternion originalRotation; 
    public float rotationSpeed = 2f;
    private UnityEngine.Vector3[] fallbackLines = new UnityEngine.Vector3[]{UnityEngine.Vector3.right, UnityEngine.Vector3.forward };

    public void RotateToQubitState()
    {
        UnityEngine.Vector3 target = QubitToBloch(state);
        UnityEngine.Vector3 start = UnityEngine.Vector3.up;
        double radian = Math.Acos(UnityEngine.Vector3.Dot(target, start));
        float angle = (float)(radian * 180 / Math.PI);

        UnityEngine.Vector3 lineDirection = UnityEngine.Vector3.Cross(start, target);
        int i = 0;
        while (UnityEngine.Vector3.Magnitude(lineDirection) < 0.0001f)
        {
            start = fallbackLines[i++];
            lineDirection = UnityEngine.Vector3.Cross(start, target);
        }


        StartCoroutine(RotateOverTime(lineDirection, angle));
    }
    
    IEnumerator RotateOverTime(UnityEngine.Vector3 lineDirection, float angle)
    {
        float rotated = 0f;

        while (rotated < angle)
        {
            float step = (angle / rotationSpeed) * Time.deltaTime;
            blochArrow.RotateAround(UnityEngine.Vector3.zero, lineDirection, step);
            rotated += step;
            yield return null;
        }

        //to negate the accumulated floating point errors
        blochArrow.position = originalPosition;
        blochArrow.rotation = originalRotation;
        blochArrow.RotateAround(UnityEngine.Vector3.zero, lineDirection, angle);
    }

    UnityEngine.Vector3 QubitToBloch(Qubit qubit)
    {
        double x = 2 * (Complex.Conjugate(qubit.alpha) * qubit.beta).Real;
        double z = 2 * (Complex.Conjugate(qubit.alpha) * qubit.beta).Imaginary;
        double y = qubit.alpha.Magnitude * qubit.alpha.Magnitude - qubit.beta.Magnitude * qubit.beta.Magnitude;

        return new UnityEngine.Vector3((float)x, (float)y, (float)z).normalized;
    }


    public void Start()
    {
        state = new Qubit(1, 0);
        originalPosition = blochArrow.position;
        originalRotation = blochArrow.rotation;
    }
    
    public event Action QuantumProgram;

    void Update()
    {
        if (Input.GetKeyUp("c"))
        {
            state = new Qubit(1, 0);
            blochArrow.position = originalPosition;
            blochArrow.rotation = originalRotation;
            if (QuantumProgram != null)
            {
                QuantumProgram.Invoke();
                //UnityEngine.Debug.Log("alpha: " + state.alpha + ", beta: " + state.beta);
                RotateToQubitState();
            }
        }
    }

    public void ClearQuantumProgram()
    {
        QuantumProgram = null;
    }
    
    public int GetActionsLenght()
    {
        if (QuantumProgram == null)
            return 0;

        return QuantumProgram.GetInvocationList().Length;
    }
}
