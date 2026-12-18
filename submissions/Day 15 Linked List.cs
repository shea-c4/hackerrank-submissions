

	public static  Node insert(Node head,int data)
	{
        if ( head == null ) {
            head = new Node(data);
            return head;
        }
        
        Node next = head;
        while ( next.next != null) {
            next = next.next;
        }
        next.next = new Node(data);
        
        return head;
    }

