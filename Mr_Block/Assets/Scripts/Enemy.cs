using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    [SerializeField] protected float rotationSpeed = 90f;
    
    [SerializeField] protected float patrollingSpeed = 8f;
    [SerializeField] protected Transform[] wayPoints;
    [SerializeField] protected Vector3 targetPosition;
    [SerializeField] protected int currentIndexPoint;

    [SerializeField] protected float minScale = 0.5f, maxScale = 1.6f;
    [SerializeField] protected float scalingFactor = 1f, scalingSpeed = 15f, currentScale;
    [SerializeField] protected float timer = 0f, totalDelay = 2f;
    [SerializeField] protected bool isWaiting = false;

    protected virtual void assignWayPoints()
    {
        if (wayPoints.Length > 0)
        {
            transform.position = wayPoints[currentIndexPoint].position;
            targetPosition = wayPoints[currentIndexPoint].position;
        }
    }

    protected void RotateEnemy()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime * Vector3.forward);
    }

    protected void Patrolling()
    {
        if(Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            currentIndexPoint = (currentIndexPoint + 1) % wayPoints.Length;
            targetPosition = wayPoints[currentIndexPoint].position;
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, patrollingSpeed * Time.deltaTime);
        }
    }

    protected void HandleScaling()
    {
        if(isWaiting)
        {
            Timer();
        }
        else
        {
            AutoScaling();
        }
    }

    protected void InitializeScaling()
    {
        currentScale = minScale;
        ApplyCurrentScale();
    }

    protected void AutoScaling()
    {
        currentScale += scalingFactor * scalingSpeed * Time.deltaTime;
        currentScale = Mathf.Clamp(currentScale, minScale, maxScale);

        if(currentScale == minScale || currentScale == maxScale)
        {
            scalingFactor = -scalingFactor;
            isWaiting = true;
        }

        ApplyCurrentScale();
    }

    private void ApplyCurrentScale()
    {
        transform.localScale = new Vector3(currentScale, currentScale, 1f);
    }

    private void Timer()
    {
        timer += Time.deltaTime;
        if(timer >= totalDelay)
        {
            isWaiting = false;
            timer = 0f;
        }
    }

}