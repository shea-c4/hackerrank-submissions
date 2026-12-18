

    // Complete the insertNodeAtTail function below.

    /*
     * For your reference:
     *
     * SinglyLinkedListNode {
     *     int data;
     *     SinglyLinkedListNode next;
     * }
     *
     */
    static SinglyLinkedListNode insertNodeAtTail(SinglyLinkedListNode head, int data) {
        if (head == null)
        {
            head = new SinglyLinkedListNode(data);
        }
        else
        {
            var cur = head;
            while (cur.next != null)
            {
                cur = cur.next;
            }
            cur.next = new SinglyLinkedListNode(data);
        }
        
        return head;
    }

