using UnityEngine;

namespace ChristmasCouple.Core
{
    /// <summary>Maillages procéduraux pour le décor placeholder (sapin, toits, chapeaux).</summary>
    public static class MeshFactory
    {
        /// <summary>Cône posé sur Y=0, pointe vers le haut.</summary>
        public static Mesh CreateCone(float radius, float height, int segments = 16)
        {
            Vector3[] vertices = new Vector3[segments + 1];
            Vector3[] normals = new Vector3[segments + 1];

            vertices[0] = new Vector3(0f, height, 0f);
            normals[0] = Vector3.up;

            float slope = radius / Mathf.Max(0.01f, height);
            for (int i = 0; i < segments; i++)
            {
                float angle = i / (float)segments * Mathf.PI * 2f;
                float x = Mathf.Cos(angle);
                float z = Mathf.Sin(angle);

                vertices[i + 1] = new Vector3(x * radius, 0f, z * radius);
                normals[i + 1] = new Vector3(x, slope, z).normalized;
            }

            int[] triangles = new int[segments * 3];
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                triangles[i * 3 + 0] = 0;
                triangles[i * 3 + 1] = next + 1;
                triangles[i * 3 + 2] = i + 1;
            }

            return Build("Cone", vertices, normals, triangles);
        }

        /// <summary>Pyramide posée sur Y=0 (toits de maison, chapeaux).</summary>
        public static Mesh CreatePyramid(float width, float depth, float height)
        {
            Vector3[] vertices =
            {
                new Vector3(-width * 0.5f, 0f, -depth * 0.5f),
                new Vector3(width * 0.5f, 0f, -depth * 0.5f),
                new Vector3(width * 0.5f, 0f, depth * 0.5f),
                new Vector3(-width * 0.5f, 0f, depth * 0.5f),
                new Vector3(0f, height, 0f)
            };

            int[] triangles =
            {
                0, 4, 1,
                1, 4, 2,
                2, 4, 3,
                3, 4, 0,
                0, 1, 2,
                0, 2, 3
            };

            return Build("Pyramid", vertices, null, triangles);
        }

        private static Mesh Build(string name, Vector3[] vertices, Vector3[] normals, int[] triangles)
        {
            Mesh mesh = new Mesh { name = name };
            mesh.vertices = vertices;
            mesh.triangles = triangles;

            if (normals != null)
                mesh.normals = normals;
            else
                mesh.RecalculateNormals();

            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
