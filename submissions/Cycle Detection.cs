

    // Complete the hasCycle function below.

    /*
     * For your reference:
     *
     * SinglyLinkedListNode {
     *     int data;
     *     SinglyLinkedListNode next;
     * }
     *
     */
    static bool hasCycle(SinglyLinkedListNode head) {
        if (head == null)
        {
            return false;
        }

        HashSet<SinglyLinkedListNode> nodes = new HashSet<SinglyLinkedListNode>();

        var cur = head;
        while (cur != null)
        {
            nodes.Add(cur);

            if (cur.next != null && nodes.Contains(cur.next))
            {
                return true;
            }

            cur = cur.next;
        }

        return false;
    }

