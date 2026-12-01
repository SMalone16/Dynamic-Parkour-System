/*
MIT License

Copyright (c) 2023 Èric Canela
Contact: knela96@gmail.com or @knela96 twitter

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (Dynamic Parkour System), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Climbing
{
    [ExecuteInEditMode]
    public class HandlePoints : MonoBehaviour
    {
        [Header("Helper Properties")]
        public PointType pointType;
        [SerializeField] private GameObject pointPrefab;
        [Min(0.05f)] [SerializeField] private float posInterval = 0.5f;

        [Header("Update")]
        [SerializeField] private bool deleteAll;
        [SerializeField] private bool createIndicators;
        [SerializeField] private bool updatePoints;

        [Header("Helper Utilities")]
        public Point furthestLeft;
        public Point furthestRight;
        public List<Point> pointsInOrder = new List<Point>();

        void HandlePrefab()
        {
            pointPrefab = Resources.Load("Climbing/GPoint") as GameObject;

            if (pointPrefab == null)
            {
                Debug.Log("No Point Prefab Found");
            }
        }

        void Update()
        {
            if (Application.isPlaying) return;
            if (createIndicators)
            {
                createIndicators = false;
                HandlePrefab();
                if (pointPrefab == null || pointPrefab.GetComponent<Point>() == null) return;
                DeteleAll();
                CreateIndicators();
                UpdatePoints();
            }

            if (updatePoints)
            {
                updatePoints = false;
                HandlePrefab();
                UpdatePoints();
            }

            if (deleteAll)
            {
                deleteAll = false;
                DeteleAll();
            }
        }

        void UpdatePoints()
        {
            Point[] ps = GetComponentsInChildren<Point>();

            if (ps.Length < 2 || furthestLeft == null || furthestRight == null || pointPrefab == null || pointPrefab.GetComponent<Point>() == null)
            {
                Debug.Log("No edges Indicators Found");
                return;
            }

            DeletePrevious(ps, furthestLeft, furthestRight);

            CreatePoints(furthestLeft, furthestRight);
        }

        void DeletePrevious(Point[] ps, Point furthestLeft, Point furthestRight)
        {
            for (int i = 0; i < ps.Length; i++)
            {
                if (ps[i] != furthestLeft && ps[i] != furthestRight)
                {
                    if (ps[i].gameObject != gameObject) DestroyImmediate(ps[i].gameObject);
                }
            }
        }

        void CreatePoints(Point furthestLeft, Point furthestRight)
        {
            float distance = Vector3.Distance(furthestLeft.transform.position, furthestRight.transform.position);
            float spacing = Mathf.Max(0.05f, posInterval);
            // Cap generated objects for unusually large ledges or invalid Inspector values.
            int segments = Mathf.Clamp(Mathf.CeilToInt(distance / spacing), 1, 2048);
            pointsInOrder = new List<Point>(segments + 1) { furthestLeft };
            for (int i = 1; i < segments; i++)
            {
                Vector3 position = Vector3.Lerp(furthestLeft.transform.position, furthestRight.transform.position, (float)i / segments);
                GameObject instance = Instantiate(pointPrefab, position, furthestLeft.transform.rotation, transform);
                Point point = instance.GetComponent<Point>();
                point.type = pointType;
                pointsInOrder.Add(point);
            }
            pointsInOrder.Add(furthestRight);
        }

        void DeteleAll()
        {
            Point[] ps = GetComponentsInChildren<Point>();

            for (int i = 0; i < ps.Length; i++)
            {
                if (ps[i].gameObject != gameObject) DestroyImmediate(ps[i].gameObject);
            }

            if (pointsInOrder == null) pointsInOrder = new List<Point>();
            pointsInOrder.Clear();
        }

        void CreateIndicators()
        {
            GameObject leftPoint = Instantiate(pointPrefab) as GameObject;
            GameObject rightPoint = Instantiate(pointPrefab) as GameObject;

            leftPoint.transform.parent = transform;
            leftPoint.transform.localPosition = -(Vector3.right / 2) + new Vector3(0.1f, 0f, 0f);

            rightPoint.transform.parent = transform;
            rightPoint.transform.localPosition = (Vector3.right / 2) + new Vector3(-0.1f, 0f, 0f);

            leftPoint.transform.localEulerAngles = Vector3.zero;
            rightPoint.transform.localEulerAngles = Vector3.zero;

            furthestLeft = leftPoint.GetComponent<Point>();
            furthestRight = rightPoint.GetComponent<Point>();
            furthestLeft.type = pointType;
            furthestRight.type = pointType;
        }

        public Point GetClosestPoint(Vector3 playerPos)
        {
            Point ret = null;
            if (pointsInOrder == null) return null;
            float minDist = float.PositiveInfinity;
            for (int i = 0; i < pointsInOrder.Count; i++)
            {
                if (pointsInOrder[i] == null)
                    continue;

                float dist = (pointsInOrder[i].transform.position - playerPos).sqrMagnitude;
                if (dist < minDist)
                {
                    minDist = dist;
                    ret = pointsInOrder[i];
                }
            }

            return ret;
        }
    }

}
